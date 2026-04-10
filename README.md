# Docker Compose / Postgres Notes

## Admin User
The following can be used to generate a new secure hash for an
admin user.

`python3 -c "import bcrypt; print(bcrypt.hashpw(b'A5ecure5tringMaybe', bcrypt.gensalt()).decode())"`
`$2b$12$J8hN8oR4sOF79NwFIJGMW.MuhHcZtsFJvYuokkyxCF/YezR.Nq1Ei`

## Database Connection:
With the current code the DB connection string is:
`Host=localhost;Port=5432;Database=sixbee;Username=sixbee;Password=sixbee`

Host will be "postgres" when launching the docker-compose file

Obviously this is not a secure admin password, but for the exercise this is fine.

## CS MVC App
Located under src/SixBee.Appointments as a single app to interface with the DB - trade off of a three tier system for a basic MVC app.

## Appointment List Done (approx 1h used)