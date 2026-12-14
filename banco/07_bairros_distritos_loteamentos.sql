-- Loteamentos conhecidos pelo nome e os quatro distritos rurais (centros do OpenStreetMap).
insert into governe_junto.bairros(nome,lat,lng)
select v.nome, v.lat, v.lng from (values
('Alto Karaíba',-18.95583,-48.25769),
('Chácaras Eldorado',-18.99222,-48.45026),
('Chácaras Lago Azul',-18.98708,-48.42733),
('Colinas do Sul',-18.97659,-48.26222),
('Colorado',-18.97291,-48.23844),
('Fruta do Conde',-18.93451,-48.34844),
('Itaim',-18.9024,-48.33066),
('Jardim América',-18.88338,-48.28477),
('Jardim Califórnia',-18.87144,-48.22542),
('Jardim Espanha',-18.96453,-48.24868),
('Jardim Finotti',-18.92439,-48.2564),
('Progresso',-18.9212,-48.25756),
('Renascer',-18.91671,-48.21133),
('Verde Bosque',-18.95772,-48.34176),
('Cruzeiro dos Peixotos (distrito)',-18.73971,-48.33422),
('Martinésia (distrito)',-18.71713,-48.47405),
('Miraporanga (distrito)',-19.18521,-48.52419),
('Tapuirama (distrito)',-19.15435,-48.00039)
) as v(nome,lat,lng)
where not exists (select 1 from governe_junto.bairros b where lower(b.nome)=lower(v.nome));
