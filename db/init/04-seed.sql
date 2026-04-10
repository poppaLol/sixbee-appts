INSERT INTO admin_users (email, password_hash)
VALUES (
    'admin@sixbee.local',
    '$2b$12$J8hN8oR4sOF79NwFIJGMW.MuhHcZtsFJvYuokkyxCF/YezR.Nq1Ei'
)
ON CONFLICT (email) DO NOTHING;

INSERT INTO appointments (
    name,
    appointment_datetime,
    description,
    contact_number,
    email,
    approved,
    appointment_reference
)
VALUES
(
    'Jane Smith',
    NOW() + INTERVAL '1 day',
    'Routine consultation',
    '07123456789',
    'jane.smith@example.com',
    FALSE,
    'APT-TEST-0001'
),
(
    'Mark Taylor',
    NOW() + INTERVAL '2 days',
    'Follow-up appointment',
    '07987654321',
    'mark.taylor@example.com',
    TRUE,
    'APT-TEST-0002'
);