ALTER TABLE appointments
ADD COLUMN IF NOT EXISTS appointment_reference VARCHAR(32);

CREATE UNIQUE INDEX IF NOT EXISTS ux_appointments_appointment_reference
    ON appointments (appointment_reference);