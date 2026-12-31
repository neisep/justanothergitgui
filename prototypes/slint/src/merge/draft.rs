use std::ops::Range;

pub const INCOMING: u8 = 1;
pub const CURRENT: u8 = 2;
pub const BOTH: u8 = INCOMING | CURRENT;

pub struct Block {
    pub row: usize,
    pub incoming: Vec<String>,
    pub current: Vec<String>,
}

impl Block {
    pub fn height(&self) -> usize {
        self.incoming.len().max(self.current.len()).max(1)
    }

    fn render(&self, pick: Pick) -> String {
        match pick {
            Pick::Unset => "\n".into(),
            Pick::Neither => String::new(),
            Pick::Incoming => self.incoming.concat(),
            Pick::Current => self.current.concat(),
            Pick::IncomingFirst => combine(&self.incoming, &self.current),
            Pick::CurrentFirst => combine(&self.current, &self.incoming),
        }
    }
}

// Interleave alternatives around their common lines, keeping the first click first.
fn combine(a: &[String], b: &[String]) -> String {
    let width = b.len() + 1;
    if (a.len() + 1).saturating_mul(width) > 1_000_000 {
        // Match the desktop client's memory bound on very large replacements.
        return a.concat() + &b.concat();
    }
    let mut lengths = vec![0u32; (a.len() + 1) * width];
    for i in (0..a.len()).rev() {
        for j in (0..b.len()).rev() {
            let k = i * width + j;
            lengths[k] = if a[i] == b[j] {
                1 + lengths[k + width + 1]
            } else {
                lengths[k + width].max(lengths[k + 1])
            };
        }
    }
    let (mut i, mut j) = (0, 0);
    let mut result = String::new();
    while i < a.len() || j < b.len() {
        let k = i * width + j;
        if i < a.len() && j < b.len() && a[i] == b[j] {
            result.push_str(&a[i]);
            i += 1;
            j += 1;
        } else if j == b.len() || (i < a.len() && lengths[k + width] >= lengths[k + 1]) {
            result.push_str(&a[i]);
            i += 1;
        } else {
            result.push_str(&b[j]);
            j += 1;
        }
    }
    result
}

#[derive(Clone, Copy, PartialEq, Debug)]
pub enum Pick {
    Unset,
    Neither,
    Incoming,
    Current,
    IncomingFirst,
    CurrentFirst,
}

impl Pick {
    pub fn mask(self) -> u8 {
        match self {
            Self::Incoming => INCOMING,
            Self::Current => CURRENT,
            Self::IncomingFirst | Self::CurrentFirst => BOTH,
            Self::Neither | Self::Unset => 0,
        }
    }

    pub fn toggle(self, side: u8) -> Self {
        match self.mask() ^ side {
            INCOMING => Self::Incoming,
            CURRENT => Self::Current,
            BOTH if self == Self::Incoming => Self::IncomingFirst,
            BOTH => Self::CurrentFirst,
            _ => Self::Unset,
        }
    }
}

#[derive(Clone)]
pub struct Span {
    pub range: Range<usize>,
    pub pick: Pick,
    pub edited: bool,
    pub crossed: bool,
    pub resolved: bool,
}

impl Span {
    pub fn description(&self) -> &'static str {
        if self.crossed {
            return "Edit spans blocks  ·  Undo to restore side selection";
        }
        if !self.resolved {
            return "Choose a side or type here";
        }
        if self.edited {
            return "Edited manually";
        }
        match self.pick {
            Pick::Unset => "Choose a side or type here",
            Pick::Neither => "Neither side",
            Pick::Current => "Current",
            Pick::Incoming => "Incoming",
            Pick::CurrentFirst => "Current then Incoming",
            Pick::IncomingFirst => "Incoming then Current",
        }
    }
}

#[derive(Clone, Default)]
pub struct Revision {
    pub text: String,
    pub spans: Vec<Span>,
    pub active: usize,
    pub cursor: usize,
}

pub struct Draft {
    pub blocks: Vec<Block>,
    pub context: Vec<String>,
    pub current_ref: String,
    pub incoming_ref: String,
    pub doc: Revision,
    pub pending: Option<Pick>,
    undo: Vec<Revision>,
    redo: Vec<Revision>,
    crlf: bool,
    trim_last_pick: bool,
}

fn marker(line: &str) -> bool {
    let Some(c @ (b'<' | b'>' | b'|')) = line.bytes().next() else {
        return false;
    };
    let n = line.bytes().take_while(|&b| b == c).count();
    n >= 7 && line.as_bytes().get(n).is_none_or(u8::is_ascii_whitespace)
}

impl Draft {
    pub fn parse(raw: &str) -> Result<Self, String> {
        if raw.contains('\0') {
            return Err("Cannot edit binary conflicts".into());
        }
        let text = raw.replace("\r\n", "\n");
        let mut lines = text.split_inclusive('\n').peekable();
        let mut blocks = Vec::new();
        let mut context = Vec::new();
        let mut doc = Revision::default();
        let mut row = 0;
        let mut current_ref = String::new();
        let mut incoming_ref = String::new();
        let invalid = "Incomplete, nested or unsupported conflict markers";
        let body = |s: &&str| !marker(s) && s.trim_end() != "=======";
        while let Some(line) = lines.next() {
            let Some(label) = line.strip_prefix("<<<<<<< ") else {
                if marker(line) {
                    return Err(invalid.into());
                }
                context.push(line.trim_end_matches('\n').to_owned());
                doc.text.push_str(line);
                row += 1;
                continue;
            };
            let current = std::iter::from_fn(|| lines.next_if(body))
                .map(str::to_owned)
                .collect();
            if lines.peek().is_some_and(|s| s.starts_with("||||||| ")) {
                lines.next();
                while lines.next_if(body).is_some() {}
            }
            if lines.next().map(str::trim_end) != Some("=======") {
                return Err(invalid.into());
            }
            let incoming = std::iter::from_fn(|| lines.next_if(body))
                .map(str::to_owned)
                .collect();
            let other = lines
                .next()
                .and_then(|s| s.strip_prefix(">>>>>>> "))
                .ok_or(invalid)?;
            if blocks.is_empty() {
                current_ref = label.trim().to_owned();
                incoming_ref = other.trim().to_owned();
            }
            let block = Block {
                row,
                current,
                incoming,
            };
            row += block.height();
            blocks.push(block);
            let start = doc.text.len();
            doc.text.push('\n');
            doc.spans.push(Span {
                range: start..start + 1,
                pick: Pick::Unset,
                edited: false,
                crossed: false,
                resolved: false,
            });
        }
        if blocks.is_empty() {
            return Err("No text conflict markers found".into());
        }
        doc.cursor = doc.spans[0].range.start;
        let trim_last_pick =
            !raw.ends_with('\n') && doc.spans.last().unwrap().range.end == doc.text.len();
        Ok(Self {
            blocks,
            context,
            current_ref,
            incoming_ref,
            doc,
            pending: None,
            undo: Vec::new(),
            redo: Vec::new(),
            crlf: raw.contains("\r\n"),
            trim_last_pick,
        })
    }

    pub fn ready(&self) -> bool {
        self.pending.is_none()
            && self.doc.spans.iter().all(|s| s.resolved)
            && !self.doc.text.contains('\0')
            && !self.doc.text.lines().any(marker)
    }

    pub fn result(&self) -> Result<String, String> {
        if !self.ready() {
            return Err("Resolve all conflicts before saving".into());
        }
        let text = self.doc.text.replace("\r\n", "\n");
        Ok(if self.crlf {
            text.replace('\n', "\r\n")
        } else {
            text
        })
    }

    pub fn can_undo(&self) -> bool {
        !self.undo.is_empty()
    }
    pub fn can_redo(&self) -> bool {
        !self.redo.is_empty()
    }

    fn remember(&mut self) {
        self.pending = None;
        self.redo.clear();
        // Keep the text, cursor and block decisions in one undo operation.
        self.undo.push(self.doc.clone());
        let mut bytes = 0;
        let keep = self
            .undo
            .iter()
            .rev()
            .take(128)
            .take_while(|d| {
                bytes += d.text.len() + std::mem::size_of_val(d.spans.as_slice());
                bytes <= 16 * 1024 * 1024
            })
            .count()
            .max(1);
        self.undo.drain(..self.undo.len() - keep);
    }

    pub fn history(&mut self, redo: bool) {
        self.pending = None;
        let (from, to) = if redo {
            (&mut self.redo, &mut self.undo)
        } else {
            (&mut self.undo, &mut self.redo)
        };
        if let Some(doc) = from.pop() {
            to.push(std::mem::replace(&mut self.doc, doc));
        }
    }

    pub fn navigate(&mut self, index: usize) {
        self.pending = None;
        self.doc.active = index;
        self.doc.cursor = self.doc.spans[index].range.start;
    }

    pub fn move_cursor(&mut self, cursor: usize) -> bool {
        if self.doc.cursor == cursor || !self.doc.text.is_char_boundary(cursor) {
            return false;
        }
        self.doc.cursor = cursor;
        if let Some(i) = self
            .doc
            .spans
            .iter()
            .position(|s| s.range.contains(&cursor))
            && i != self.doc.active
        {
            self.doc.active = i;
            self.pending = None;
            return true;
        }
        false
    }

    fn replacement(&self, index: usize, pick: Pick) -> String {
        let mut value = self.blocks[index].render(pick);
        if pick != Pick::Unset
            && self.trim_last_pick
            && index + 1 == self.blocks.len()
            && value.ends_with('\n')
        {
            value.pop();
        }
        value
    }

    pub fn choose(&mut self, index: usize, pick: Pick, confirmed: bool) {
        self.navigate(index);
        let old = &self.doc.spans[index];
        if old.crossed {
            return;
        }
        if old.edited && !confirmed {
            self.pending = Some(pick);
            return;
        }
        let range = old.range.clone();
        let value = self.replacement(index, pick);
        self.remember();
        self.doc.text.replace_range(range.clone(), &value);
        let delta = value.len() as isize - range.len() as isize;
        self.doc.spans[index] = Span {
            range: range.start..range.start + value.len(),
            pick,
            edited: false,
            crossed: false,
            resolved: pick != Pick::Unset,
        };
        for s in &mut self.doc.spans[index + 1..] {
            s.range = s.range.start.saturating_add_signed(delta)
                ..s.range.end.saturating_add_signed(delta);
        }
    }

    // Return true when the view only needs to refresh the caret's line.
    pub fn edit(&mut self, value: String, cursor: usize) -> bool {
        if value == self.doc.text {
            return true;
        }
        let (from, to, end) = change_range(&self.doc.text, &value, cursor);
        let single_line =
            !self.doc.text[from..to].contains('\n') && !value[from..end].contains('\n');
        let delta = value.len() as isize - self.doc.text.len() as isize;
        let old_len = self.doc.text.len();
        self.remember();
        self.doc.cursor = end;
        for i in 0..self.doc.spans.len() {
            let span = &self.doc.spans[i];
            let (a, b) = (span.range.start, span.range.end);
            if from < a && to <= a {
                self.doc.spans[i].range =
                    a.saturating_add_signed(delta)..b.saturating_add_signed(delta);
            } else if from < b
                || (from == b && b == old_len && a < b && !value[..from].ends_with('\n'))
            {
                self.doc.active = i;
                if from >= a && to <= b {
                    let original = self.replacement(i, span.pick);
                    let span = &mut self.doc.spans[i];
                    span.range.end = b.saturating_add_signed(delta);
                    let part = &value[span.range.clone()];
                    span.edited = part != original;
                    if !span.crossed {
                        span.resolved = span.pick != Pick::Unset || !part.trim().is_empty();
                    }
                    span.crossed |=
                        !part.is_empty() && !part.ends_with('\n') && span.range.end < value.len();
                } else {
                    let span = &mut self.doc.spans[i];
                    span.range = a.min(from)..if b > to {
                        b.saturating_add_signed(delta)
                    } else {
                        end
                    };
                    span.crossed = true;
                    span.edited = true;
                }
            }
        }
        self.doc.text = value;
        single_line
    }
}

// Slint reports the entire buffer. Anchor the suffix at the new caret where possible,
// so inserting a repeated character or newline updates the intended block.
fn change_range(old: &str, new: &str, cursor: usize) -> (usize, usize, usize) {
    let mut prefix = old
        .bytes()
        .zip(new.bytes())
        .take_while(|(a, b)| a == b)
        .count();
    let mut suffix = old
        .bytes()
        .rev()
        .zip(new.bytes().rev())
        .take_while(|(a, b)| a == b)
        .count();
    if new.is_char_boundary(cursor) && new.len() - cursor <= suffix {
        suffix = new.len() - cursor;
        prefix = prefix.min(old.len() - suffix).min(cursor);
    } else {
        suffix = suffix.min(old.len() - prefix).min(new.len() - prefix);
    }
    while !old.is_char_boundary(prefix) {
        prefix -= 1;
    }
    while !old.is_char_boundary(old.len() - suffix) || !new.is_char_boundary(new.len() - suffix) {
        suffix -= 1;
    }
    (prefix, old.len() - suffix, new.len() - suffix)
}
