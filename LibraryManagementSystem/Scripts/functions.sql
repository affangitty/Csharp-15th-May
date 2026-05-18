-- PostgreSQL functions for Community Library

-- 1) Total unpaid fine for a member
CREATE OR REPLACE FUNCTION calculate_member_fine(p_member_id uuid)
RETURNS numeric
LANGUAGE sql
STABLE
AS $$
    SELECT COALESCE(SUM(amount - amount_paid), 0)::numeric(12,2)
    FROM fines
    WHERE member_id = p_member_id;
$$;

-- 2) Available book titles under a category (distinct books that have ≥1 available copy)
CREATE OR REPLACE FUNCTION get_available_books_by_category(p_category_id uuid)
RETURNS TABLE (
    book_id uuid,
    title text,
    author text,
    available_copy_count bigint
)
LANGUAGE sql
STABLE
AS $$
    SELECT b.id,
           b.title,
           b.author,
           COUNT(bc.id)::bigint AS available_copy_count
    FROM books b
    INNER JOIN book_copies bc ON bc.book_id = b.id AND bc.status = 0 -- Available
    WHERE b.category_id = p_category_id
    GROUP BY b.id, b.title, b.author;
$$;

-- 3) Borrowing + fine snapshot for dashboards
CREATE OR REPLACE FUNCTION get_member_borrowing_summary(p_member_id uuid)
RETURNS TABLE (
    active_borrowings bigint,
    returned_borrowings bigint,
    total_unpaid_fine numeric
)
LANGUAGE sql
STABLE
AS $$
    SELECT
        (SELECT COUNT(*)::bigint FROM borrowings br WHERE br.member_id = p_member_id AND br.status = 0),
        (SELECT COUNT(*)::bigint FROM borrowings br WHERE br.member_id = p_member_id AND br.status = 1),
        calculate_member_fine(p_member_id);
$$;
