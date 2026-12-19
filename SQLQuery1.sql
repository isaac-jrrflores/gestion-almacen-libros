-- Elimina los roles asociados a los usuarios con ese correo
DELETE FROM AspNetUserRoles 
WHERE UserId IN (SELECT Id FROM AspNetUsers WHERE Email = 'hola@gmail.com');

-- Elimina los usuarios duplicados
DELETE FROM AspNetUsers 
WHERE Email = 'hola@gmail.com';