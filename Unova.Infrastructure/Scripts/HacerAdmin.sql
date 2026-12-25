    /*
        Da el rol admin a un usuario ya registrado.
    
        1. Selecciona la base de datos de Unova.
        2. Cambia el email de @Email.
        3. Ejecuta el script. Se puede repetir: no duplica el rol.
    
        El usuario debe cerrar sesión y volver a entrar para que se aplique,
        porque el rol viaja dentro del token.
    */
    
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    
    DECLARE @Email nvarchar(256) = N'usuario@ejemplo.com';
    
    DECLARE @UserID int, @IsActive bit;
    
    BEGIN TRANSACTION;
    
    SELECT @UserID = Id, @IsActive = IsActive
    FROM dbo.AspNetUsers WITH (UPDLOCK, HOLDLOCK)
    WHERE NormalizedEmail = UPPER(LTRIM(RTRIM(@Email)));
    
    IF @@ROWCOUNT > 1
        THROW 50001, N'Hay más de un usuario con ese email. No se ha cambiado nada.', 1;
    
    IF @UserID IS NULL
        THROW 50002, N'No existe ningún usuario con ese email. No se ha cambiado nada.', 1;
    
    IF @IsActive = 0
        THROW 50003, N'El usuario está dado de baja. Reactívalo antes de hacerlo admin.', 1;
    
    IF EXISTS (SELECT 1 FROM dbo.AspNetUserClaims WHERE UserId = @UserID AND ClaimType = N'admin')
        PRINT N'El usuario ya era admin. No se ha cambiado nada.';
    ELSE
    BEGIN
        INSERT INTO dbo.AspNetUserClaims (UserId, ClaimType, ClaimValue)
        VALUES (@UserID, N'admin', N'true');
    
        PRINT N'Hecho: el usuario ya es admin.';
    END
    
    COMMIT TRANSACTION;
    
    -- Administradores actuales
    SELECT u.Id, u.UserName, u.Email, u.IsActive
    FROM dbo.AspNetUsers u
    WHERE EXISTS (SELECT 1 FROM dbo.AspNetUserClaims c WHERE c.UserId = u.Id AND c.ClaimType = N'admin')
    ORDER BY u.UserName;
