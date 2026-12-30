use std::ops::Range;

// Slint shapes the whole TextInput on a cursor move. Keep a buffer of complete
// lines around the viewport. The draft always contains the entire document.
#[derive(Default)]
pub struct Page {
    pub bytes: Range<usize>,
    pub lines: Range<usize>,
}

impl Page {
    pub fn around(text: &str, top: usize, visible: usize, selection: Option<Range<usize>>) -> Self {
        let margin = visible.max(32);
        let target = top.saturating_sub(margin)..top + visible + margin;
        let mut lines = 0..1;
        let mut bytes = 0..text.len();
        for (i, _) in text.match_indices('\n') {
            if lines.end <= target.start && selection.as_ref().is_none_or(|s| i < s.start) {
                bytes.start = i + 1;
                lines.start = lines.end;
            }
            if lines.end >= target.end && selection.as_ref().is_none_or(|s| i >= s.end) {
                bytes.end = i;
                break;
            }
            lines.end += 1;
        }
        Self { bytes, lines }
    }

    pub fn needs_update(&self, len: usize, top: usize, visible: usize) -> bool {
        let guard = visible.max(32) / 2;
        (self.bytes.start > 0 && top < self.lines.start + guard)
            || (self.bytes.end < len && top + visible + guard > self.lines.end)
            || self.lines.len() > visible.max(32) * 4
    }

    pub fn replace(&mut self, text: &str, input: &str) -> String {
        let mut result = String::with_capacity(text.len() - self.bytes.len() + input.len());
        result.push_str(&text[..self.bytes.start]);
        result.push_str(input);
        result.push_str(&text[self.bytes.end..]);
        self.bytes.end = self.bytes.start + input.len();
        self.lines.end = self.lines.start + input.matches('\n').count() + 1;
        result
    }
}
