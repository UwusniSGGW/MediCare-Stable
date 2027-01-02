create table regions
(
    id   serial
        primary key,
    name varchar(200) not null
        unique
        constraint regions_name_check
            check (length(TRIM(BOTH FROM name)) > 0)
);

create table statuses
(
    id   serial
        primary key,
    name varchar(50) not null
        unique
        constraint statuses_name_check
            check (length(TRIM(BOTH FROM name)) > 0)
);

create table specialties
(
    id   serial
        primary key,
    name varchar(100) not null
        unique
        constraint specialties_name_check
            check (length(TRIM(BOTH FROM name)) > 0)
);

create table hospitals
(
    id        serial
        primary key,
    name      varchar(200) not null
        constraint hospitals_name_check
            check (length(TRIM(BOTH FROM name)) > 0),
    address   varchar(300) not null
        constraint hospitals_address_check
            check (length(TRIM(BOTH FROM address)) > 0),
    region_id integer      not null
        references regions
);

create table users
(
    id            serial
        primary key,
    name          varchar(50)  not null
        constraint users_name_check
            check (length(TRIM(BOTH FROM name)) > 0),
    surname       varchar(50)  not null
        constraint users_surname_check
            check (length(TRIM(BOTH FROM surname)) > 0),
    pesel         char(11)     not null
        unique
        constraint users_pesel_check
            check (pesel ~ '^[0-9]{11}$'::text),
    email         varchar(100) not null
        unique
        constraint users_email_check
            check (length(TRIM(BOTH FROM email)) > 0),
    phone varchar(20) not null
        constraint users_phone_check
            check (length(TRIM(BOTH FROM phone)) > 0),
    password_hash text not null
);

create table referrals
(
    id             serial primary key,
    nr_skierowania char(9)  not null unique
        constraint referrals_nr_skierowania_check
            check (nr_skierowania ~ '^[a-z]{3}[0-9]{6}$'),
    patient_id     integer                      not null
        references users,
    specialty_id   integer                      not null
        references specialties,
    issue_date     date    default CURRENT_DATE not null,
    is_used        boolean default false        not null
);

create table appointments
(
    id           serial
        primary key,
    hospital_id  integer   not null
        references hospitals,
    referral_id  integer
        unique
        references referrals,
    specialty_id integer   not null
        references specialties,
    start_date   timestamp not null,
    status_id    integer   not null
        references statuses
);
create table doctors
(
    id           serial primary key,
    name         varchar(50) not null check (length(trim(name)) > 0),
    surname      varchar(50) not null check (length(trim(surname)) > 0),
    hospital_id  integer     not null references hospitals,
    specialty_id integer     not null references specialties
);
