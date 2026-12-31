use crate::PatchRow;

pub const LIMIT: usize = 12_000;

fn number(n: &mut usize) -> slint::SharedString {
    let current = n.to_string();
    *n += 1;
    current.into()
}

fn hunk_start(range: &str, sign: char) -> Option<usize> {
    range.strip_prefix(sign)?.split(',').next()?.parse().ok()
}

pub fn preview(text: &str, split: bool) -> (Vec<PatchRow>, bool) {
    let start = text.find("\n@@ ").map_or(0, |i| i + 1);
    let mut lines = text[start..].lines().peekable();
    let mut rows = Vec::new();
    let (mut old, mut new) = (0, 0);
    let mut hunk = false;
    while let Some(line) = lines.next() {
        if rows.len() == LIMIT {
            return (rows, true);
        }
        if let Some(header) = line.strip_prefix("@@ ") {
            let mut fields = header.split_whitespace();
            if let (Some(a), Some(b)) = (
                fields.next().and_then(|s| hunk_start(s, '-')),
                fields.next().and_then(|s| hunk_start(s, '+')),
            ) {
                (old, new) = (a, b);
                hunk = true;
            }
        }
        let mut row = PatchRow::default();
        match (hunk, line.as_bytes().first()) {
            (true, Some(b'-')) => {
                let first = rows.len();
                row.left = line.into();
                row.old = number(&mut old);
                row.removed = true;
                rows.push(row);
                if split {
                    // Excess deletions may precede additions that still fit in the visible rows.
                    let mut truncated = false;
                    while let Some(del) = lines.next_if(|s| s.starts_with('-')) {
                        if rows.len() == LIMIT {
                            truncated = true;
                            continue;
                        }
                        rows.push(PatchRow {
                            left: del.into(),
                            old: number(&mut old),
                            removed: true,
                            ..Default::default()
                        });
                    }
                    for row in &mut rows[first..] {
                        let Some(add) = lines.next_if(|s| s.starts_with('+')) else {
                            break;
                        };
                        row.right = add.into();
                        row.new = number(&mut new);
                        row.added = true;
                    }
                    if truncated {
                        return (rows, true);
                    }
                }
                continue;
            }
            (true, Some(b'+')) => {
                if split {
                    row.right = line.into();
                } else {
                    row.left = line.into();
                }
                row.added = true;
                row.new = number(&mut new);
            }
            (true, Some(b' ')) => {
                row.left = line.into();
                if split {
                    row.right = row.left.clone();
                }
                row.old = number(&mut old);
                row.new = number(&mut new);
            }
            _ => {
                row.left = line.into();
                row.header = true;
            }
        }
        rows.push(row);
    }
    (rows, false)
}

#[cfg(test)]
mod tests {
    use super::*;
    #[test]
    fn aligns_changes_and_resets_numbers() {
        let text = "diff --git a/a b/a\n@@ -12,2 +14,3 @@\n-old\n+one\n+two\n context\n@@ -88 +89 @@\n-x\n+y";
        let (rows, limited) = preview(text, true);
        assert!(!limited);
        assert_eq!(rows.len(), 6);
        assert_eq!(rows[1].right, "+one");
        assert_eq!(rows[3].old, "13");
        assert_eq!(rows[3].new, "16");
        assert_eq!(rows[5].new, "89");
        assert_eq!(preview(text, false).0[2].left, "+one");
    }

    #[test]
    fn caps_large_replacements() {
        let text = format!("@@ -1,12000 +1 @@\n{}+paired\n", "-old\n".repeat(LIMIT));
        let (rows, limited) = preview(&text, true);
        assert!(limited);
        assert_eq!(rows.len(), LIMIT);
        assert_eq!(rows[1].right, "+paired");
    }
}
