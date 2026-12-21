INSERT INTO regions (name) VALUES
                               ('Ursynów'), ('Wilanów'), ('Włochy'), ('Ursus'), ('Mokotów'), ('Wawer'),
                               ('Ochota'), ('Wola'), ('Bemowo'), ('Bielany'), ('Białołęka'), ('Żoliborz'),
                               ('Śródmieście'), ('Praga Północ'), ('Praga Południe'), ('Targówek'),
                               ('Rembertów'), ('Wesoła');

INSERT INTO statuses (name) VALUES
                                ('available'),
                                ('booked'),
                                ('cancelled'),
                                ('completed');

INSERT INTO specialties (name) VALUES
                                   ('Kardiologia'),
                                   ('Ortopedia'),
                                   ('Neurologia'),
                                   ('Dermatologia');

INSERT INTO hospitals (name, address, region_id) VALUES
                                                     ('Szpital Południowy', 'ul. rtm. Witolda Pileckiego 99, Warszawa', 1),
                                                     ('Narodowy Instytut Onkologii im. Marii Skłodowskiej-Curie', 'ul. W. K. Roentgena 5, Warszawa', 1),
                                                     ('Szpital Medicover', 'al. Rzeczypospolitej 5, Warszawa', 2),
                                                     ('Państwowy Instytut Medyczny MSWiA', 'ul. Wołoska 137, Warszawa', 5),
                                                     ('Instytut Psychiatrii i Neurologii', 'ul. Jana III Sobieskiego 9, Warszawa', 5),
                                                     ('Szpital Czerniakowski', 'ul. Stępińska 19/25, Warszawa', 5),
                                                     ('Międzyleski Szpital Specjalistyczny', 'ul. Bursztynowa 2, Warszawa', 6),
                                                     ('Instytut „Pomnik – Centrum Zdrowia Dziecka”', 'al. Dzieci Polskich 20, Warszawa', 6),
                                                     ('Narodowy Instytut Kardiologii', 'ul. Alpejska 42, Warszawa', 6),
                                                     ('Centralny Szpital Kliniczny UCK WUM', 'ul. Stefana Banacha 1a, Warszawa', 7),
                                                     ('Dziecięcy Szpital Kliniczny UCK WUM', 'ul. Żwirki i Wigury 63a, Warszawa', 7),
                                                     ('Szpital Wolski im. dr Anny Gostyńskiej', 'ul. Marcina Kasprzaka 17, Warszawa', 8),
                                                     ('Centrum Medyczne Żelazna (Szpital św. Zofii)', 'ul. Żelazna 90, Warszawa', 8),
                                                     ('Szpital Bielański im. ks. Jerzego Popiełuszki', 'ul. Cegłowska 80, Warszawa', 10),
                                                     ('Szpital Kliniczny Dzieciątka Jezus UCK WUM', 'ul. Williama Heerleina Lindleya 4, Warszawa', 13),
                                                     ('Szpital Kliniczny im. ks. Anny Mazowieckiej', 'ul. Karowa 2, Warszawa', 13),
                                                     ('Szpital Kliniczny im. prof. W. Orłowskiego', 'ul. Czerniakowska 231, Warszawa', 13),
                                                     ('Szpital Praski p.w. Przemienienia Pańskiego', 'al. Solidarności 67, Warszawa', 14),
                                                     ('Wojskowy Instytut Medyczny', 'ul. Szaserów 128, Warszawa', 15),
                                                     ('Szpital Grochowski im. dr. med. Rafała Masztaka', 'ul. Grenadierów 51/59, Warszawa', 15),
                                                     ('Mazowiecki Szpital Bródnowski', 'ul. Ludwika Kondratowicza 8, Warszawa', 16);
