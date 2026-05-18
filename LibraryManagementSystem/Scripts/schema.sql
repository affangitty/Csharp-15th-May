
CREATE TABLE IF NOT EXISTS book_categories (
    id uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    name text NOT NULL UNIQUE,
    description text NULL
);

CREATE TABLE IF NOT EXISTS members (
    id uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    full_name text NOT NULL,
    phone text NOT NULL,
    email text NOT NULL UNIQUE,
    membership_type smallint NOT NULL,
    is_active boolean NOT NULL DEFAULT TRUE,
    created_at_utc timestamptz NOT NULL DEFAULT now()
);

CREATE INDEX IF NOT EXISTS ix_members_phone ON members (phone);
CREATE INDEX IF NOT EXISTS ix_members_email ON members (email);

CREATE TABLE IF NOT EXISTS books (
    id uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    title text NOT NULL,
    author text NOT NULL,
    isbn text NULL,
    category_id uuid NOT NULL REFERENCES book_categories (id) ON DELETE RESTRICT,
    created_at_utc timestamptz NOT NULL DEFAULT now()
);

CREATE INDEX IF NOT EXISTS ix_books_category ON books (category_id);
CREATE INDEX IF NOT EXISTS ix_books_title_lower ON books (lower(title));
CREATE INDEX IF NOT EXISTS ix_books_author_lower ON books (lower(author));

CREATE TABLE IF NOT EXISTS book_copies (
    id uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    book_id uuid NOT NULL REFERENCES books (id) ON DELETE CASCADE,
    copy_code text NOT NULL UNIQUE,
    status smallint NOT NULL
);

CREATE INDEX IF NOT EXISTS ix_book_copies_book ON book_copies (book_id);

CREATE TABLE IF NOT EXISTS borrowings (
    id uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    member_id uuid NOT NULL REFERENCES members (id) ON DELETE RESTRICT,
    book_copy_id uuid NOT NULL REFERENCES book_copies (id) ON DELETE RESTRICT,
    book_id uuid NOT NULL REFERENCES books (id) ON DELETE RESTRICT,
    checkout_utc timestamptz NOT NULL,
    due_utc timestamptz NOT NULL,
    returned_utc timestamptz NULL,
    status smallint NOT NULL
);

CREATE INDEX IF NOT EXISTS ix_borrowings_member_status ON borrowings (member_id, status);
CREATE INDEX IF NOT EXISTS ix_borrowings_book_member_active
    ON borrowings (book_id, member_id)
    WHERE status = 0; -- Active

CREATE INDEX IF NOT EXISTS ix_borrowings_due ON borrowings (due_utc) WHERE status = 0;

CREATE TABLE IF NOT EXISTS fines (
    id uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    member_id uuid NOT NULL REFERENCES members (id) ON DELETE RESTRICT,
    borrowing_id uuid NOT NULL UNIQUE REFERENCES borrowings (id) ON DELETE RESTRICT,
    amount numeric(12,2) NOT NULL,
    amount_paid numeric(12,2) NOT NULL DEFAULT 0,
    created_at_utc timestamptz NOT NULL DEFAULT now()
);

CREATE INDEX IF NOT EXISTS ix_fines_member ON fines (member_id);

CREATE TABLE IF NOT EXISTS fine_payments (
    id uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    fine_id uuid NOT NULL REFERENCES fines (id) ON DELETE CASCADE,
    member_id uuid NOT NULL REFERENCES members (id) ON DELETE RESTRICT,
    amount numeric(12,2) NOT NULL,
    paid_at_utc timestamptz NOT NULL DEFAULT now()
);

CREATE INDEX IF NOT EXISTS ix_fine_payments_member ON fine_payments (member_id);
