use slint::{Color, Model, ModelExt, ModelRc, SharedString, VecModel};
use std::rc::Rc;

use super::{CodeRow, Token, draft::Draft};

pub fn color(rgb: u32) -> Color {
    Color::from_argb_encoded(0xff00_0000 | rgb)
}

// Only tokenize visible lines. Fragments are plain text, so source markup is literal.
fn tokens(line: &str) -> ModelRc<Token> {
    // Let the text engine place tabs, combining marks and wide glyphs. Offsets
    // in the fixed-width syntax layer would otherwise drift from the caret.
    if line.contains('\t') || line.chars().any(|c| c >= '\u{300}') {
        return ModelRc::new(VecModel::from(vec![Token {
            value: line.into(),
            ink: color(0xe0e5ee),
            offset: 0,
        }]));
    }
    let mut runs: Vec<(usize, usize, i32, u32)> = Vec::new();
    let mut rest = line;
    let mut offset = 0;
    while !rest.is_empty() {
        let (length, ink) = if rest.starts_with("//") {
            (rest.len(), 0x829a89)
        } else if let Some(after) = rest.strip_prefix('"') {
            let mut escaped = false;
            let mut end = rest.len();
            for (i, c) in after.char_indices() {
                if c == '"' && !escaped {
                    end = i + 2;
                    break;
                }
                escaped = c == '\\' && !escaped;
            }
            (end, 0xe9bb80)
        } else {
            let len = rest
                .find(|c: char| !c.is_alphanumeric() && c != '_')
                .unwrap_or(rest.len());
            if len == 0 {
                (rest.chars().next().unwrap().len_utf8(), 0xe0e5ee)
            } else {
                let keyword = matches!(
                    &rest[..len],
                    "using"
                        | "namespace"
                        | "private"
                        | "public"
                        | "internal"
                        | "static"
                        | "class"
                        | "readonly"
                        | "sealed"
                        | "async"
                        | "await"
                        | "string"
                        | "var"
                        | "bool"
                        | "void"
                        | "return"
                        | "if"
                        | "else"
                        | "new"
                        | "let"
                        | "fn"
                        | "pub"
                        | "const"
                        | "true"
                        | "false"
                        | "null"
                        | "int"
                        | "struct"
                        | "function"
                );
                (len, if keyword { 0xc8a6ff } else { 0xe0e5ee })
            }
        };
        let value = &rest[..length];
        if !value.trim().is_empty() {
            let start = line.len() - rest.len();
            if let Some(last) = runs.last_mut()
                && last.3 == ink
            {
                last.1 = start + length;
            } else {
                runs.push((start, start + length, offset, ink));
            }
        }
        offset += value.chars().count() as i32;
        rest = &rest[length..];
    }
    ModelRc::new(VecModel::from(
        runs.into_iter()
            .map(|(start, end, offset, ink)| Token {
                value: line[start..end].into(),
                ink: color(ink),
                offset,
            })
            .collect::<Vec<_>>(),
    ))
}

#[derive(Clone)]
pub struct Line {
    text: SharedString,
    number: usize,
    block: i32,
    first: bool,
    last: bool,
}

impl Line {
    fn new(text: &str, number: usize) -> Self {
        Self {
            text: text.trim_end_matches('\n').into(),
            number,
            block: -1,
            first: false,
            last: false,
        }
    }
}

pub fn model(lines: Rc<VecModel<Line>>) -> ModelRc<CodeRow> {
    ModelRc::new(lines.map(|line| CodeRow {
        tokens: tokens(&line.text),
        number: if line.number > 0 {
            line.number.to_string().into()
        } else {
            SharedString::default()
        },
        block: line.block,
        first: line.first,
        last: line.last,
    }))
}

pub fn source(draft: &Draft, incoming: bool) -> (ModelRc<CodeRow>, i32) {
    let mut rows = Vec::new();
    let mut context = draft.context.iter();
    let mut number = 1;
    for (index, block) in draft.blocks.iter().enumerate() {
        while rows.len() < block.row {
            rows.push(Line::new(context.next().unwrap(), number));
            number += 1;
        }
        let lines = if incoming {
            &block.incoming
        } else {
            &block.current
        };
        for i in 0..block.height() {
            let mut line = if let Some(text) = lines.get(i) {
                number += 1;
                Line::new(text, number - 1)
            } else {
                Line::new("", 0)
            };
            line.block = index as i32;
            line.first = i == 0;
            line.last = i + 1 == block.height();
            rows.push(line);
        }
    }
    for text in context {
        rows.push(Line::new(text, number));
        number += 1;
    }
    let columns = rows.iter().map(|r| r.text.len()).max().unwrap_or(0);
    (model(Rc::new(VecModel::from(rows))), columns as i32)
}

// Typing in one line leaves the others and their syntax components intact.
pub fn update_line(output: &VecModel<Line>, draft: &Draft) {
    let doc = &draft.doc;
    let prefix = &doc.text[..doc.cursor];
    let index = prefix.matches('\n').count();
    let start = prefix.rfind('\n').map_or(0, |i| i + 1);
    let text = doc.text[start..].split('\n').next().unwrap();
    let mut line = output.row_data(index).unwrap();
    line.text = text.into();
    output.set_row_data(index, line);
}

pub fn update(output: &VecModel<Line>, draft: &Draft) {
    let mut offset = 0;
    let mut spans = draft.doc.spans.iter().enumerate().peekable();
    let rows = draft.doc.text.split('\n').map(|text| {
        let end = offset + text.len() + 1;
        while spans
            .peek()
            .is_some_and(|(_, s)| s.range.end <= offset || s.range.is_empty())
        {
            spans.next();
        }
        let mut line = Line::new(text, 0);
        if let Some((i, span)) = spans.peek().filter(|(_, s)| s.range.start < end) {
            line.block = *i as i32;
            line.first = span.range.start >= offset;
            line.last = span.range.end <= end;
        }
        offset = end;
        line
    });
    output.set_vec(rows.collect::<Vec<_>>());
}
