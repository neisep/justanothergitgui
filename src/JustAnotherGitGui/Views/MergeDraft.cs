using System.Text;
using AvaloniaEdit.Document;
using JustAnotherGitGui.Services;

namespace JustAnotherGitGui.Views;

internal sealed record BlockSpan(int Start, int Length, ConflictSide Pick = 0, bool IncomingFirst = false,
    bool Omitted = false, bool Edited = false, bool Crossed = false, bool Resolved = false)
{
    internal int End => Start + Length;
}

// The document is the user's result, including edits outside conflicts. Only replace
// the range belonging to a selected block. Marker hints are drawn, never inserted.
internal sealed class MergeDraft
{
    private readonly Conflict conflict;
    private BlockSpan[] spans;
    private BlockSpan[]? applying;

    internal TextDocument Document { get; }
    internal IReadOnlyList<BlockSpan> Spans => spans;
    internal bool CanSave => spans.All(s => s.Resolved) && Conflict.IsResolvedText(Document.Text);
    internal string Result => conflict.ManualResult(Document.Text);

    internal MergeDraft(Conflict conflict)
    {
        this.conflict = conflict;
        var text = new StringBuilder();
        spans = new BlockSpan[conflict.Sections.Count];
        for (int i = 0; i < spans.Length; i++)
        {
            text.Append(Lf(conflict.Sections[i].Before));
            spans[i] = new BlockSpan(text.Length, 1);
            text.Append('\n');
        }
        text.Append(Lf(conflict.After));
        Document = new TextDocument(text.ToString());
        Document.Changed += OnChange;
    }

    private static string Lf(string text) => text.Replace("\r\n", "\n");

    private string Render(int index, BlockSpan span)
    {
        if (span.Pick == 0) return span.Omitted ? "" : "\n";
        var text = Lf(conflict.Sections[index].TextFor(span.Pick, span.IncomingFirst));
        if (index == spans.Length - 1 && conflict.After.Length == 0 && !conflict.HasFinalNewline && text.EndsWith('\n'))
            return text[..^1];
        return text;
    }

    internal void Choose(int index, ConflictSide pick, bool omit, bool replaceEdit)
    {
        var old = spans[index];
        if (old.Crossed || old.Edited && !replaceEdit)
            throw new InvalidOperationException("Keep the manual edit or confirm replacement.");

        var incomingFirst = pick == ConflictSide.Both && old.Pick == ConflictSide.Incoming;
        var span = new BlockSpan(old.Start, 0, pick, incomingFirst, omit, Resolved: omit || pick != 0);
        var contents = Render(index, span);
        var next = (BlockSpan[])spans.Clone();
        next[index] = span with { Length = contents.Length };
        var delta = contents.Length - old.Length;
        for (int i = index + 1; i < next.Length; i++)
            next[i] = next[i] with { Start = next[i].Start + delta };

        using (Document.RunUpdate())
        {
            applying = next;
            try
            {
                if (old.Length == 0 && contents.Length == 0) Record(next);
                else Document.Replace(old.Start, old.Length, contents);
            }
            finally { applying = null; }
        }
    }

    private void OnChange(object? sender, DocumentChangeEventArgs e)
    {
        // Undo and redo replay the stored ranges in the same operation as the text.
        if (!Document.UndoStack.AcceptChanges) return;
        if (applying != null)
        {
            Record(applying);
            return;
        }

        var next = (BlockSpan[])spans.Clone();
        int from = e.Offset, to = from + e.RemovalLength, delta = e.InsertionLength - e.RemovalLength;
        for (int i = 0; i < spans.Length; i++)
        {
            var span = spans[i];
            if (from < span.Start && to <= span.Start)
            {
                next[i] = span with { Start = span.Start + delta };
                continue;
            }

            // Text appended at EOF still belongs to the last block without a final newline.
            bool append = from == span.End && from == Document.TextLength - delta && span.Length > 0
                && Document.GetCharAt(from - 1) != '\n';
            if (from >= span.End && !append) continue;

            if (from >= span.Start && to <= span.End)
            {
                var length = span.Length + delta;
                var text = Document.GetText(span.Start, length);
                var joinsNext = length > 0 && !text.EndsWith('\n') && span.Start + length < Document.TextLength;
                next[i] = span with
                {
                    Length = length,
                    Edited = text != Render(i, span),
                    Crossed = span.Crossed || joinsNext,
                    Resolved = span.Crossed ? span.Resolved : span.Pick != 0 || span.Omitted || !string.IsNullOrWhiteSpace(text)
                };
            }
            else
            {
                // A paste across a boundary cannot silently resolve an untouched block.
                int start = e.GetNewOffset(span.Start, AnchorMovementType.BeforeInsertion);
                int end = e.GetNewOffset(span.End, AnchorMovementType.AfterInsertion);
                next[i] = span with { Start = start, Length = end - start, Edited = true, Crossed = true };
            }
        }
        Record(next);
    }

    private void Record(BlockSpan[] next)
    {
        Document.UndoStack.Push(new RestoreSpans(this, spans, next));
        spans = next;
    }

    private sealed class RestoreSpans(MergeDraft owner, BlockSpan[] before, BlockSpan[] after) : IUndoableOperation
    {
        public void Undo() => owner.spans = before;
        public void Redo() => owner.spans = after;
    }

    internal string PrepareSave()
    {
        if (!CanSave) throw new InvalidDataException("Resolve each conflict before saving.");
        for (int i = 0; i < spans.Length; i++)
        {
            var span = spans[i];
            var section = conflict.Sections[i];
            if (span.Edited || span.Omitted) section.Replace(Document.GetText(span.Start, span.Length));
            else section.Take(span.Pick, span.IncomingFirst);
        }
        return Result;
    }
}
