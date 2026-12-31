use super::draft::{CURRENT, Draft, INCOMING, Pick};
use super::{page::Page, rows};
use slint::Model;

const ONE: &str = "<<<<<<< HEAD\nours\n=======\ntheirs\n>>>>>>> topic\n";

fn two() -> Draft {
    Draft::parse(&format!("top\n{ONE}middle\n{ONE}end\n")).unwrap()
}

#[test]
fn choices_preserve_click_order_and_one_copy_of_shared_lines() {
    let raw = "<<<<<<< HEAD\na\ncommon\nb\n=======\nc\ncommon\nd\n>>>>>>> topic\n";
    let mut draft = Draft::parse(raw).unwrap();
    assert!(!draft.ready());
    assert_eq!(draft.doc.text, "\n");
    for (first, second, expected) in [
        (INCOMING, CURRENT, "c\na\ncommon\nd\nb\n"),
        (CURRENT, INCOMING, "a\nc\ncommon\nb\nd\n"),
    ] {
        let both = Pick::Unset.toggle(first).toggle(second);
        draft.choose(0, both, false);
        assert_eq!(draft.result().unwrap(), expected);
        assert_eq!(both.toggle(first).mask(), second);
        draft.choose(0, both.toggle(first).toggle(second), false);
        assert!(!draft.ready());
    }
}

#[test]
fn deletion_neither_and_clear_are_separate_undoable_decisions() {
    let raw = "before\n<<<<<<< HEAD\n=======\nnew\n>>>>>>> topic\nafter\n";
    let mut d = Draft::parse(raw).unwrap();
    d.choose(0, Pick::Current, false);
    assert_eq!(d.result().unwrap(), "before\nafter\n");
    d.choose(0, Pick::Neither, false);
    assert_eq!(d.result().unwrap(), "before\nafter\n");
    d.choose(0, Pick::Unset, false);
    assert!(d.result().is_err());
    d.history(false);
    assert_eq!(d.doc.spans[0].pick, Pick::Neither);
    d.history(false);
    assert_eq!(d.doc.spans[0].pick, Pick::Current);
    d.history(true);
    d.history(true);
    assert!(!d.ready());
}

#[test]
fn diff3_crlf_no_final_newline_and_unicode_are_preserved() {
    let raw =
        "ö\r\n<<<<<<< HEAD\r\nä\r\n||||||| parent\r\nbase\r\n=======\r\n🎯\r\n>>>>>>> feature";
    let mut d = Draft::parse(raw).unwrap();
    assert_eq!((&*d.current_ref, &*d.incoming_ref), ("HEAD", "feature"));
    d.choose(0, Pick::Current, false);
    assert_eq!(d.result().unwrap(), "ö\r\nä");
    d.edit("ö\nå".into(), "ö\nå".len());
    assert_eq!(d.result().unwrap(), "ö\r\nå");
    d.edit("ö\nå!".into(), "ö\nå!".len());
    assert!(d.doc.spans[0].edited);
    d.choose(0, Pick::Incoming, false);
    assert!(!d.ready());
    d.choose(0, Pick::Incoming, true);
    assert_eq!(d.result().unwrap(), "ö\r\n🎯");
}

#[test]
fn manual_edits_survive_other_choices_and_need_confirmation_to_overwrite() {
    let mut d = two();
    d.edit("top\nmanual\nmiddle\n\nend\n".into(), 10);
    assert!(d.doc.spans[0].resolved);
    assert!(!d.doc.spans[1].resolved);
    d.edit("🐙top\nmanual\nmiddle\n\nend\n".into(), 4);
    d.choose(1, Pick::Current, false);
    let first = d.result().unwrap();
    assert_eq!(first, "🐙top\nmanual\nmiddle\nours\nend\n");
    d.choose(0, Pick::Incoming, false);
    assert_eq!(d.pending, Some(Pick::Incoming));
    assert_eq!(d.doc.text, first);
    assert!(!d.ready());
    d.choose(0, Pick::Incoming, true);
    assert_eq!(d.result().unwrap(), "🐙top\ntheirs\nmiddle\nours\nend\n");
    d.history(false);
    assert_eq!(d.result().unwrap(), first);
    assert!(d.doc.spans[0].edited);
    d.history(true);
    assert!(!d.doc.spans[0].edited);
    d.history(false);
    d.history(false);
    assert!(!d.ready());
    d.choose(1, Pick::Incoming, false);
    assert!(!d.can_redo());
}

#[test]
fn crossing_boundaries_keeps_unresolved_blocks_locked_until_undo() {
    let mut d = two();
    d.choose(0, Pick::Incoming, false);
    let previous = d.doc.text.clone();
    d.edit("top\nreplaced\nend\n".into(), 13);
    assert!(d.doc.spans.iter().all(|s| s.crossed));
    assert!(!d.ready());
    d.choose(1, Pick::Current, true);
    assert_eq!(d.doc.text, "top\nreplaced\nend\n");
    d.history(false);
    assert_eq!(d.doc.text, previous);
    assert!(!d.doc.spans[0].crossed);
    d.choose(1, Pick::Current, false);
    assert!(d.ready());
}

#[test]
fn whitespace_and_conflict_markers_cannot_resolve_a_block() {
    let mut d = Draft::parse(ONE).unwrap();
    d.edit("  \n".into(), 2);
    assert!(d.result().is_err());
    for marker in [
        "<<<<<<< HEAD",
        ">>>>>>> topic",
        "||||||| base",
        "<<<<<<<<",
        "a\0b",
    ] {
        d.edit(format!("{marker}\n"), marker.len());
        assert!(d.result().is_err(), "{marker}");
    }
    d.edit("heading\n=======\n".into(), 16);
    assert!(d.ready());
}

#[test]
fn rejects_malformed_nested_or_binary_sources() {
    for raw in [
        "",
        "nothing",
        "a\0b",
        "<<<<<<< HEAD\n=======\n",
        "<<<<<<< A\n<<<<<<< B\n=======\n>>>>>>> C",
        ">>>>>>> orphan",
        "<<<<<<< a\n=======\n=======\n>>>>>>> b",
    ] {
        assert!(Draft::parse(raw).is_err(), "{raw}");
    }
}

#[test]
fn repeated_newline_is_inserted_in_the_intended_block() {
    let mut d = Draft::parse(&ONE.repeat(2)).unwrap();
    d.edit("\n\n\n".into(), 1);
    assert_eq!(d.doc.spans[0].range, 0..2);
    assert_eq!(d.doc.spans[1].range, 2..3);
    assert!(d.move_cursor(2));
    assert_eq!(d.doc.active, 1);
    d.choose(1, Pick::Incoming, false);
    assert_eq!(d.doc.text, "\n\ntheirs\n");
    d.choose(0, Pick::Current, true);
    assert_eq!(d.result().unwrap(), "ours\ntheirs\n");
}

#[test]
fn source_padding_aligns_blocks_without_adding_line_numbers() {
    let raw = format!("{}tail\n{ONE}", ONE.replace("theirs", "one\ntwo\nthree"));
    let mut d = Draft::parse(&raw).unwrap();
    let (a, _) = rows::source(&d, true);
    let (b, _) = rows::source(&d, false);
    assert_eq!(a.row_count(), b.row_count());
    assert_eq!(a.row_data(4).unwrap().block, 1);
    assert_eq!(b.row_data(4).unwrap().block, 1);
    assert_eq!(b.row_data(2).unwrap().number, "");
    assert_eq!(b.row_data(3).unwrap().number, "2");
    d.choose(0, Pick::Incoming, false);
    let data = std::rc::Rc::new(slint::VecModel::default());
    rows::update(&data, &d);
    let output = rows::model(data);
    assert!(output.row_data(0).unwrap().first);
    assert!(output.row_data(2).unwrap().last);
    assert_eq!(output.row_data(4).unwrap().block, 1);
}

#[test]
fn page_edits_preserve_text_before_and_after_the_visible_lines() {
    let text = "öä\n".repeat(5000);
    for top in [0, 1, 150, 3498, 4999, 5000] {
        let mut p = Page::around(&text, top, 20, None);
        assert!(p.lines.contains(&top));
        assert!(p.lines.len() <= 84);
        let buffer = &text[p.bytes.clone()];
        assert_eq!(buffer.split('\n').count(), p.lines.len());
        assert_eq!(p.replace(&text, buffer), text);
        let at = p.bytes.start;
        let mut expected = text.clone();
        expected.insert_str(at, "🤖\n");
        assert_eq!(p.replace(&text, &format!("🤖\n{buffer}")), expected);
        assert_eq!(p.lines.len(), buffer.split('\n').count() + 1);
    }
    let p = Page::around(&text, 2550, 18, Some(0..text.len()));
    assert_eq!(p.bytes, 0..text.len());
    assert_eq!(p.lines, 0..5001);
}

#[test]
fn editing_a_later_page_keeps_earlier_decisions_and_complete_undo_history() {
    let context = "räksmörgås\n".repeat(5000);
    let mut d = Draft::parse(&format!("{ONE}{context}{ONE}")).unwrap();
    d.choose(0, Pick::Current, false);
    let before = d.doc.text.clone();
    let mut page = Page::around(&before, 5000, 20, None);
    let mut input = before[page.bytes.clone()].to_owned();
    let local = d.doc.spans[1].range.start - page.bytes.start;
    input.insert_str(local, "sista");
    let next = page.replace(&before, &input);
    assert!(d.edit(next, page.bytes.start + local + 5));
    assert_eq!(d.result().unwrap(), format!("ours\n{context}sista\n"));
    assert_eq!(d.doc.active, 1);
    d.history(false);
    assert_eq!(d.doc.text, before);
    assert!(!d.ready());
    d.history(true);
    assert!(d.ready());
    let all = Page::around(&d.doc.text, 5000, 20, Some(2..d.doc.cursor));
    assert_eq!(all.bytes.start, 0);
    assert_eq!(all.bytes.end, d.doc.text.len());
}

#[test]
fn inline_edits_refresh_syntax_without_moving_other_blocks() {
    let mut d = two();
    let data = std::rc::Rc::new(slint::VecModel::default());
    rows::update(&data, &d);
    let output = rows::model(data.clone());
    assert!(d.edit(
        "top\nreturn \"å\";\nmiddle\n\nend\n".into(),
        "top\nreturn \"å\";".len()
    ));
    rows::update_line(&data, &d);
    let active = output.row_data(1).unwrap();
    assert!(active.first && active.last);
    assert_eq!(active.tokens.row_data(0).unwrap().value, "return");
    assert_eq!(active.tokens.row_data(1).unwrap().value, "\"å\"");
    assert_eq!(output.row_data(3).unwrap().block, 1);
    assert!(!d.edit(
        "top\nreturn \"å\";\nextra\nmiddle\n\nend\n".into(),
        "top\nreturn \"å\";\nextra".len()
    ));
    rows::update(&data, &d);
    assert_eq!(output.row_data(4).unwrap().block, 1);
}

#[test]
fn undo_history_is_bounded_and_new_edits_discard_redo() {
    let mut d = Draft::parse(ONE).unwrap();
    for i in 1..=140 {
        d.edit(format!("{i}\n"), i.to_string().len());
    }
    for _ in 0..128 {
        assert!(d.can_undo());
        d.history(false);
    }
    assert_eq!(d.doc.text, "12\n");
    assert!(!d.can_undo());
    assert!(d.can_redo());
    d.edit("ny\n".into(), 2);
    assert!(!d.can_redo());
}
