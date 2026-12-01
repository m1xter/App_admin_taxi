insert into public.taxis (plate, driver_name, status)
values
  ('ABC-123', 'Juan Pérez', 'available'),
  ('XYZ-789', 'María López', 'busy')
on conflict (plate) do nothing;
