INSERT INTO network_sites (id,name) VALUES (1,'Астана-Центр'),(2,'Алматы-Магистраль') ON CONFLICT (id) DO NOTHING;
-- Demo password: Demo123! (ASP.NET Core Identity PasswordHasher v3 hash)
INSERT INTO app_users (id,login,role,password_hash) VALUES
(1,'dispatcher.demo','Dispatcher','AQAAAAIAAYagAAAAE3Jpcy1jYWJsZS1kZW1vLXNhbHRn6o5HOOqeOTE7DUU/mHLi/dTLvnNmn8TwgbvFtKJpEg=='),
(2,'electrician.demo','Electrician','AQAAAAIAAYagAAAAE3Jpcy1jYWJsZS1kZW1vLXNhbHRn6o5HOOqeOTE7DUU/mHLi/dTLvnNmn8TwgbvFtKJpEg==') ON CONFLICT (id) DO UPDATE SET password_hash=EXCLUDED.password_hash WHERE app_users.password_hash='';
INSERT INTO cable_tickets (id,title,description,status,site_id,created_by_user_id,assignee_user_id) VALUES
(1,'Обрыв кабеля на участке Астана','Потеряна связь после земляных работ.','New',1,1,NULL),
(2,'Повреждение магистрали Алматы','Нестабильный сигнал после грозы.','InProgress',2,1,2),
(3,'Износ линии на участке Астана','Плановая замена повреждённого отрезка.','Closed',1,1,2),
(4,'Отменён выезд на участок Алматы','Дублирующая заявка после уточнения адреса.','Cancelled',2,1,NULL) ON CONFLICT (id) DO NOTHING;
INSERT INTO ticket_status_history (ticket_id,from_status,to_status,changed_by_user_id)
SELECT v.ticket_id,v.from_status,v.to_status,v.changed_by_user_id
FROM (VALUES
 (1,NULL::varchar,'New',1),(2,NULL::varchar,'New',1),(2,'New','InProgress',2),
 (3,NULL::varchar,'New',1),(3,'New','InProgress',2),(3,'InProgress','Closed',2),
 (4,NULL::varchar,'New',1),(4,'New','Cancelled',1)
) AS v(ticket_id,from_status,to_status,changed_by_user_id)
WHERE NOT EXISTS (
 SELECT 1 FROM ticket_status_history h
 WHERE h.ticket_id=v.ticket_id AND h.from_status IS NOT DISTINCT FROM v.from_status AND h.to_status=v.to_status
);
SELECT setval(pg_get_serial_sequence('network_sites','id'),GREATEST((SELECT max(id) FROM network_sites),1));
SELECT setval(pg_get_serial_sequence('app_users','id'),GREATEST((SELECT max(id) FROM app_users),1));
SELECT setval(pg_get_serial_sequence('cable_tickets','id'),GREATEST((SELECT max(id) FROM cable_tickets),1));
SELECT setval(pg_get_serial_sequence('ticket_status_history','id'),GREATEST((SELECT max(id) FROM ticket_status_history),1));
