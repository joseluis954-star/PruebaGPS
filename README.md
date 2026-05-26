# Módulo de Integración GPS - Prueba Técnica

Este proyecto es una solución integral desarrollada en **.NET 8 Web API** para el control de telemetría de unidades, acoplada a un Frontend dinámico y responsivo con **HTML5, JavaScript asíncrono y Bootstrap**.

##  Instrucciones para la Base de Datos (SQL Server)

Para probar la solución en su equipo local, siga estos pasos para montar la persistencia:

1. Abra **SQL Server Management Studio (SSMS)**.
2. Cree una nueva Base de Datos llamada exactamente: `IncidenciasGPS`.
3. Ejecute el siguiente script SQL para crear la tabla e insertar los 20 registros iniciales de prueba:
=====================================================================================================================================================================================
```sql
CREATE TABLE IncidenciaGPS (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    NumeroEconomico VARCHAR(20) NOT NULL,
    NombreUnidad VARCHAR(100) NOT NULL,
    Latitud DECIMAL(9,6) NOT NULL,
    Longitud DECIMAL(9,6) NOT NULL,
    FechaHoraPosicion DATETIME NOT NULL,
    Incidencia VARCHAR(250) NULL
);


INSERT INTO HistoricoIncidencias (NumeroEconomico, NombreUnidad, Latitud, Longitud, FechaHoraPosicion, Incidencia, FechaHoraIncidencia)
VALUES 
('ECO-101', 'Tractocamión Kenworth T680', 25.686614, -100.316109, DATEADD(minute, -10, GETDATE()), 'Exceso de velocidad (>110 km/h)', DATEADD(minute, -8, GETDATE())),
('ECO-105', 'Camioneta Isuzu ELF 300', 19.432608, -99.133209, DATEADD(minute, -25, GETDATE()), 'Parada no autorizada en autopista', DATEADD(minute, -20, GETDATE())),
('ECO-204', 'Tractocamión International ProStar', 24.027720, -104.653176, DATEADD(minute, -5, GETDATE()), 'Frenado brusco detectado', DATEADD(minute, -5, GETDATE())),
('ECO-312', 'Full Remolque Freightliner Cascadia', 20.659698, -103.349609, DATEADD(hour, -1, GETDATE()), 'Desvío de ruta establecida', DATEADD(minute, -50, GETDATE())),
('ECO-115', 'Tractocamión Kenworth W900', 25.879720, -97.504170, DATEADD(minute, -15, GETDATE()), 'Apertura de puertas en zona de riesgo', DATEADD(minute, -12, GETDATE())),
('ECO-402', 'Camión Torton Volvo VNL', 19.041296, -98.206199, DATEADD(minute, -40, GETDATE()), 'Alerta de temperatura de motor alta', DATEADD(minute, -35, GETDATE())),
('ECO-102', 'Tractocamión Kenworth T880', 25.724720, -100.313000, DATEADD(minute, -30, GETDATE()), 'Bajo nivel de combustible crítico', DATEADD(minute, -28, GETDATE())),
('ECO-501', 'PickUp Ford F-250 Supervisión', 21.161908, -101.683100, DATEADD(minute, -8, GETDATE()), 'Revisión preventiva de bitácora', DATEADD(minute, -8, GETDATE())),
('ECO-220', 'Tractocamión Shacman X3000', 20.588060, -100.388890, DATEADD(hour, -2, GETDATE()), 'Pérdida de señal GPS por 15 min', DATEADD(hour, -1, GETDATE())),
('ECO-108', 'Tractocamión Scania R450', 16.752220, -93.115280, DATEADD(minute, -12, GETDATE()), 'Botón de pánico activado por operador', DATEADD(minute, -12, GETDATE())),
('ECO-305', 'Tractocamión Freightliner M2', 22.156460, -100.985540, DATEADD(minute, -50, GETDATE()), 'Exceso de tiempo en ralentí', DATEADD(minute, -45, GETDATE())),
('ECO-110', 'Camioneta Ram 4000 Caja Seca', 20.967370, -89.592580, DATEADD(minute, -18, GETDATE()), 'Falla en sistema de frenos ABS', DATEADD(minute, -15, GETDATE())),
('ECO-415', 'Tractocamión Kenworth T680', 25.542220, -103.406390, DATEADD(minute, -6, GETDATE()), 'Impacto leve / Colisión detectada', DATEADD(minute, -6, GETDATE())),
('ECO-202', 'Tractocamión International', 19.292500, -99.656940, DATEADD(hour, -3, GETDATE()), 'Combustible extraído ilegalmente (Ordeña)', DATEADD(hour, -3, GETDATE())),
('ECO-130', 'Tractocamión Volvo VNL 860', 31.690360, -106.424540, DATEADD(minute, -22, GETDATE()), 'Exceso de velocidad (>110 km/h)', DATEADD(minute, -20, GETDATE())),
('ECO-550', 'Camión Unitario Hino 300', 21.019010, -101.257360, DATEADD(minute, -4, GETDATE()), 'Alerta de proximidad delantera', DATEADD(minute, -4, GETDATE())),
('ECO-112', 'Tractocamión Kenworth T680', 25.423210, -101.005300, DATEADD(minute, -14, GETDATE()), 'Desconexión de batería principal', DATEADD(minute, -14, GETDATE())),
('ECO-333', 'Full Remolque Freightliner', 19.182100, -96.140900, DATEADD(minute, -35, GETDATE()), 'Uso de ruta no autorizada', DATEADD(minute, -30, GETDATE())),
('ECO-106', 'Camioneta Isuzu ELF 400', 20.672040, -101.351240, DATEADD(hour, -1, GETDATE()), 'Parada prolongada en zona roja', DATEADD(minute, -45, GETDATE())),
('ECO-444', 'Tractocamión Mercedes-Benz Actros', 19.317500, -98.241390, DATEADD(minute, -9, GETDATE()), 'Alerta de fatiga en cámara de operador', DATEADD(minute, -8, GETDATE()));
GO

=====================================================================================================================================================================================
4. Cambie la cadena de conexión en el archivo appsettings.json del proyecto apuntando a su servidor local

Simulación del Servicio de Alertas (SMTP)
El sistema utiliza el método seguro de desarrollo SmtpDeliveryMethod.SpecifiedPickupDirectory. Al hacer clic en "Notificar Incidencia", 
el sistema redactará el correo en HTML comercial y depositará de forma exitosa el archivo físico .eml en la carpeta temporal de su sistema operativo (%temp%), 
garantizando que la lógica del flujo está completa sin comprometer contraseñas en texto plano.