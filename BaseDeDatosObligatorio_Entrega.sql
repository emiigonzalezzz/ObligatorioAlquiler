/*
  Sistema de Gestion de Alquiler de Equipamiento Audiovisual
  Base de datos: AlquilerEquipamiento
  Script de instalacion para SQL Server Express

  IMPORTANTE:
  - Si la base ya existe, el script se detiene sin modificarla.
  - Si no existe, crea la base, sus tablas, relaciones y datos iniciales.
  - No elimina bases ni registros.
*/

USE [master];
GO

IF DB_ID(N'AlquilerEquipamiento') IS NOT NULL
BEGIN
    PRINT N'La base AlquilerEquipamiento ya existe. No se realizaron cambios.';
    THROW 50001, 'La base AlquilerEquipamiento ya existe. Para una instalacion limpia, utilice otra instancia o realice un respaldo antes de cualquier reemplazo.', 1;
END;
GO

CREATE DATABASE [AlquilerEquipamiento];
GO

USE [AlquilerEquipamiento];
GO
GO
/****** Objeto: Table [dbo].[ADQUISICION] Fecha de script: 16/12/2026 4:13:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[ADQUISICION](
	[idAdquisicion] [int] IDENTITY(1,1) NOT NULL,
	[fechaAdquisicion] [date] NOT NULL,
	[idProveedor] [int] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[idAdquisicion] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Objeto: Table [dbo].[CARGO_ADICIONAL] Fecha de script: 16/12/2026 4:13:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[CARGO_ADICIONAL](
	[idCargo] [int] IDENTITY(1,1) NOT NULL,
	[concepto] [varchar](100) NOT NULL,
	[importe] [numeric](10, 2) NOT NULL,
	[fecha] [date] NOT NULL,
	[observaciones] [varchar](500) NULL,
	[idContratacion] [int] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[idCargo] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Objeto: Table [dbo].[CLIENTES] Fecha de script: 16/12/2026 4:13:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[CLIENTES](
	[idCliente] [int] IDENTITY(1,1) NOT NULL,
	[nombre] [varchar](100) NOT NULL,
	[direccion] [varchar](150) NULL,
	[email] [varchar](100) NULL,
	[telefono] [varchar](20) NULL,
	[activo] [bit] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[idCliente] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Objeto: Table [dbo].[CONTRATACION] Fecha de script: 16/12/2026 4:13:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[CONTRATACION](
	[idContratacion] [int] IDENTITY(1,1) NOT NULL,
	[fechaContratacion] [date] NOT NULL,
	[estadoContratacion] [varchar](30) NOT NULL,
	[fechaInicioAlquiler] [date] NOT NULL,
	[fechaFinAlquiler] [date] NOT NULL,
	[idSolicitud] [int] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[idContratacion] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Objeto: Table [dbo].[DEPOSITO] Fecha de script: 16/12/2026 4:13:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[DEPOSITO](
	[idDeposito] [int] IDENTITY(1,1) NOT NULL,
	[nombre] [varchar](100) NOT NULL,
	[direccion] [varchar](150) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[idDeposito] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Objeto: Table [dbo].[DETALLE_ADQUISICION] Fecha de script: 16/12/2026 4:13:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[DETALLE_ADQUISICION](
	[idDetalleAdquisicion] [int] IDENTITY(1,1) NOT NULL,
	[cantidad] [int] NOT NULL,
	[costoUnitario] [numeric](10, 2) NOT NULL,
	[idAdquisicion] [int] NOT NULL,
	[idEquipamiento] [int] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[idDetalleAdquisicion] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Objeto: Table [dbo].[DETALLE_CONTRATACION] Fecha de script: 16/12/2026 4:13:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[DETALLE_CONTRATACION](
	[idDetalleContratacion] [int] IDENTITY(1,1) NOT NULL,
	[cantidadContratada] [int] NOT NULL,
	[precioUnitarioAcordado] [numeric](10, 2) NOT NULL,
	[idContratacion] [int] NOT NULL,
	[idEquipamiento] [int] NOT NULL,
	[idTarifa] [int] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[idDetalleContratacion] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Objeto: Table [dbo].[DETALLE_DEVOLUCION] Fecha de script: 16/12/2026 4:13:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[DETALLE_DEVOLUCION](
	[idDetalleDevolucion] [int] IDENTITY(1,1) NOT NULL,
	[estadoRecibido] [varchar](50) NOT NULL,
	[dañoDetectado] [varchar](500) NULL,
	[faltante] [int] NOT NULL,
	[observaciones] [varchar](500) NULL,
	[idDevolucion] [int] NOT NULL,
	[idEquipamiento] [int] NOT NULL,
	[cantidadRecibida] [int] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[idDetalleDevolucion] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Objeto: Table [dbo].[DETALLE_SOLICITUD] Fecha de script: 16/12/2026 4:13:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[DETALLE_SOLICITUD](
	[idDetalle] [int] IDENTITY(1,1) NOT NULL,
	[cantidadSolicitada] [int] NOT NULL,
	[observaciones] [varchar](500) NULL,
	[idSolicitud] [int] NOT NULL,
	[idTipoEquipamiento] [int] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[idDetalle] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Objeto: Table [dbo].[DEVOLUCION] Fecha de script: 16/12/2026 4:13:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[DEVOLUCION](
	[idDevolucion] [int] IDENTITY(1,1) NOT NULL,
	[fechaHora] [datetime2](7) NOT NULL,
	[estadoGeneral] [varchar](50) NOT NULL,
	[observaciones] [varchar](500) NULL,
	[idContratacion] [int] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[idDevolucion] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Objeto: Table [dbo].[EMPRESAS] Fecha de script: 16/12/2026 4:13:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[EMPRESAS](
	[idCliente] [int] NOT NULL,
	[razonSocial] [varchar](100) NOT NULL,
	[RUT] [varchar](20) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[idCliente] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
UNIQUE NONCLUSTERED 
(
	[RUT] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Objeto: Table [dbo].[ENTREGA] Fecha de script: 16/12/2026 4:13:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[ENTREGA](
	[idEntrega] [int] IDENTITY(1,1) NOT NULL,
	[fechaHora] [datetime2](7) NOT NULL,
	[modalidad] [varchar](50) NOT NULL,
	[lugar] [varchar](150) NOT NULL,
	[idContratacion] [int] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[idEntrega] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Objeto: Table [dbo].[EQUIPAMIENTO] Fecha de script: 16/12/2026 4:13:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[EQUIPAMIENTO](
	[idEquipamiento] [int] IDENTITY(1,1) NOT NULL,
	[nombre] [varchar](100) NOT NULL,
	[descripcion] [varchar](500) NULL,
	[estado] [varchar](30) NOT NULL,
	[idTipoEquipamiento] [int] NOT NULL,
	[idDeposito] [int] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[idEquipamiento] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Objeto: Table [dbo].[EQUIPO_INDIVIDUALIZABLE] Fecha de script: 16/12/2026 4:13:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[EQUIPO_INDIVIDUALIZABLE](
	[idEquipamiento] [int] NOT NULL,
	[numeroSerie] [varchar](50) NOT NULL,
	[modelo] [varchar](100) NULL,
	[marca] [varchar](100) NULL,
PRIMARY KEY CLUSTERED 
(
	[idEquipamiento] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
UNIQUE NONCLUSTERED 
(
	[numeroSerie] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Objeto: Table [dbo].[EQUIPO_POR_CANTIDAD] Fecha de script: 16/12/2026 4:13:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[EQUIPO_POR_CANTIDAD](
	[idEquipamiento] [int] NOT NULL,
	[cantidadTotal] [int] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[idEquipamiento] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Objeto: Table [dbo].[EVENTO] Fecha de script: 16/12/2026 4:13:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[EVENTO](
	[idEvento] [int] IDENTITY(1,1) NOT NULL,
	[fechaEvento] [date] NOT NULL,
	[horaInicio] [varchar](8) NOT NULL,
	[horaFin] [varchar](8) NOT NULL,
	[ubicacion] [varchar](150) NOT NULL,
	[cantidadAsistentes] [int] NOT NULL,
	[idSolicitud] [int] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[idEvento] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Objeto: Table [dbo].[MANTENIMIENTO] Fecha de script: 16/12/2026 4:13:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[MANTENIMIENTO](
	[idMantenimiento] [int] IDENTITY(1,1) NOT NULL,
	[fecha] [date] NOT NULL,
	[motivo] [varchar](200) NOT NULL,
	[tipoMantenimiento] [varchar](50) NOT NULL,
	[resultado] [varchar](200) NULL,
	[costo] [numeric](10, 2) NOT NULL,
	[idEquipamiento] [int] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[idMantenimiento] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Objeto: Table [dbo].[ORGANIZACION] Fecha de script: 16/12/2026 4:13:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[ORGANIZACION](
	[idCliente] [int] NOT NULL,
	[nombre] [varchar](100) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[idCliente] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Objeto: Table [dbo].[PAGO] Fecha de script: 16/12/2026 4:13:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[PAGO](
	[idPago] [int] IDENTITY(1,1) NOT NULL,
	[importe] [numeric](10, 2) NOT NULL,
	[fechaPago] [date] NOT NULL,
	[idContratacion] [int] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[idPago] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Objeto: Table [dbo].[PARTICULAR] Fecha de script: 16/12/2026 4:13:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[PARTICULAR](
	[idCliente] [int] NOT NULL,
	[documento] [varchar](20) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[idCliente] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
UNIQUE NONCLUSTERED 
(
	[documento] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Objeto: Table [dbo].[PREPARACION] Fecha de script: 16/12/2026 4:13:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[PREPARACION](
	[idPreparacion] [int] IDENTITY(1,1) NOT NULL,
	[fecha] [date] NOT NULL,
	[estado] [varchar](30) NOT NULL,
	[observaciones] [varchar](500) NULL,
	[idContratacion] [int] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[idPreparacion] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Objeto: Table [dbo].[PROVEEDOR] Fecha de script: 16/12/2026 4:13:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[PROVEEDOR](
	[idProveedor] [int] IDENTITY(1,1) NOT NULL,
	[nombre] [varchar](100) NOT NULL,
	[direccion] [varchar](150) NULL,
	[telefono] [varchar](20) NULL,
	[email] [varchar](100) NULL,
PRIMARY KEY CLUSTERED 
(
	[idProveedor] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Objeto: Table [dbo].[RESERVA_EQUIPO] Fecha de script: 16/12/2026 4:13:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[RESERVA_EQUIPO](
	[idReserva] [int] IDENTITY(1,1) NOT NULL,
	[fechaDesde] [date] NOT NULL,
	[fechaHasta] [date] NOT NULL,
	[estadoReserva] [varchar](30) NOT NULL,
	[idEquipamiento] [int] NOT NULL,
	[idContratacion] [int] NOT NULL,
	[idEquipamientoContratado] [int] NULL,
PRIMARY KEY CLUSTERED 
(
	[idReserva] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Objeto: Table [dbo].[SOLICITUD] Fecha de script: 16/12/2026 4:13:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[SOLICITUD](
	[idSolicitud] [int] IDENTITY(1,1) NOT NULL,
	[fechaSolicitud] [date] NOT NULL,
	[estadoSolicitud] [varchar](30) NOT NULL,
	[observaciones] [varchar](500) NULL,
	[idCliente] [int] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[idSolicitud] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Objeto: Table [dbo].[TARIFA] Fecha de script: 16/12/2026 4:13:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[TARIFA](
	[idTarifa] [int] IDENTITY(1,1) NOT NULL,
	[precio] [numeric](10, 2) NOT NULL,
	[modalidad] [varchar](50) NOT NULL,
	[fechaDesde] [date] NOT NULL,
	[fechaHasta] [date] NOT NULL,
	[idTipoEquipamiento] [int] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[idTarifa] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Objeto: Table [dbo].[TIPO_EQUIPAMIENTO] Fecha de script: 16/12/2026 4:13:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[TIPO_EQUIPAMIENTO](
	[idTipoEquipamiento] [int] IDENTITY(1,1) NOT NULL,
	[nombre] [varchar](100) NOT NULL,
	[descripcion] [varchar](500) NULL,
PRIMARY KEY CLUSTERED 
(
	[idTipoEquipamiento] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Objeto: Table [dbo].[TRASLADO] Fecha de script: 16/12/2026 4:13:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[TRASLADO](
	[idTraslado] [int] IDENTITY(1,1) NOT NULL,
	[fechaTraslado] [date] NOT NULL,
	[observaciones] [varchar](500) NULL,
	[idEquipamiento] [int] NOT NULL,
	[idDepositoOrigen] [int] NOT NULL,
	[idDepositoDestino] [int] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[idTraslado] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Objeto: Table [dbo].[VALORACION] Fecha de script: 16/12/2026 4:13:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[VALORACION](
	[idValoracion] [int] IDENTITY(1,1) NOT NULL,
	[puntuacion] [int] NOT NULL,
	[comentario] [varchar](500) NULL,
	[fecha] [date] NOT NULL,
	[idContratacion] [int] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[idValoracion] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
ALTER TABLE [dbo].[CLIENTES] ADD  DEFAULT ((1)) FOR [activo]
GO
ALTER TABLE [dbo].[DETALLE_DEVOLUCION] ADD  CONSTRAINT [DF_DETALLE_DEVOLUCION_cantidadRecibida]  DEFAULT ((0)) FOR [cantidadRecibida]
GO
ALTER TABLE [dbo].[ADQUISICION]  WITH CHECK ADD FOREIGN KEY([idProveedor])
REFERENCES [dbo].[PROVEEDOR] ([idProveedor])
GO
ALTER TABLE [dbo].[CARGO_ADICIONAL]  WITH CHECK ADD FOREIGN KEY([idContratacion])
REFERENCES [dbo].[CONTRATACION] ([idContratacion])
GO
ALTER TABLE [dbo].[CONTRATACION]  WITH CHECK ADD FOREIGN KEY([idSolicitud])
REFERENCES [dbo].[SOLICITUD] ([idSolicitud])
GO
ALTER TABLE [dbo].[DETALLE_ADQUISICION]  WITH CHECK ADD FOREIGN KEY([idAdquisicion])
REFERENCES [dbo].[ADQUISICION] ([idAdquisicion])
GO
ALTER TABLE [dbo].[DETALLE_ADQUISICION]  WITH CHECK ADD FOREIGN KEY([idEquipamiento])
REFERENCES [dbo].[EQUIPAMIENTO] ([idEquipamiento])
GO
ALTER TABLE [dbo].[DETALLE_CONTRATACION]  WITH CHECK ADD FOREIGN KEY([idContratacion])
REFERENCES [dbo].[CONTRATACION] ([idContratacion])
GO
ALTER TABLE [dbo].[DETALLE_CONTRATACION]  WITH CHECK ADD FOREIGN KEY([idEquipamiento])
REFERENCES [dbo].[EQUIPAMIENTO] ([idEquipamiento])
GO
ALTER TABLE [dbo].[DETALLE_CONTRATACION]  WITH CHECK ADD FOREIGN KEY([idTarifa])
REFERENCES [dbo].[TARIFA] ([idTarifa])
GO
ALTER TABLE [dbo].[DETALLE_DEVOLUCION]  WITH CHECK ADD FOREIGN KEY([idDevolucion])
REFERENCES [dbo].[DEVOLUCION] ([idDevolucion])
GO
ALTER TABLE [dbo].[DETALLE_DEVOLUCION]  WITH CHECK ADD FOREIGN KEY([idEquipamiento])
REFERENCES [dbo].[EQUIPAMIENTO] ([idEquipamiento])
GO
ALTER TABLE [dbo].[DETALLE_SOLICITUD]  WITH CHECK ADD FOREIGN KEY([idSolicitud])
REFERENCES [dbo].[SOLICITUD] ([idSolicitud])
GO
ALTER TABLE [dbo].[DETALLE_SOLICITUD]  WITH CHECK ADD FOREIGN KEY([idTipoEquipamiento])
REFERENCES [dbo].[TIPO_EQUIPAMIENTO] ([idTipoEquipamiento])
GO
ALTER TABLE [dbo].[DEVOLUCION]  WITH CHECK ADD FOREIGN KEY([idContratacion])
REFERENCES [dbo].[CONTRATACION] ([idContratacion])
GO
ALTER TABLE [dbo].[EMPRESAS]  WITH CHECK ADD FOREIGN KEY([idCliente])
REFERENCES [dbo].[CLIENTES] ([idCliente])
GO
ALTER TABLE [dbo].[ENTREGA]  WITH CHECK ADD FOREIGN KEY([idContratacion])
REFERENCES [dbo].[CONTRATACION] ([idContratacion])
GO
ALTER TABLE [dbo].[EQUIPAMIENTO]  WITH CHECK ADD FOREIGN KEY([idDeposito])
REFERENCES [dbo].[DEPOSITO] ([idDeposito])
GO
ALTER TABLE [dbo].[EQUIPAMIENTO]  WITH CHECK ADD FOREIGN KEY([idTipoEquipamiento])
REFERENCES [dbo].[TIPO_EQUIPAMIENTO] ([idTipoEquipamiento])
GO
ALTER TABLE [dbo].[EQUIPO_INDIVIDUALIZABLE]  WITH CHECK ADD FOREIGN KEY([idEquipamiento])
REFERENCES [dbo].[EQUIPAMIENTO] ([idEquipamiento])
GO
ALTER TABLE [dbo].[EQUIPO_POR_CANTIDAD]  WITH CHECK ADD FOREIGN KEY([idEquipamiento])
REFERENCES [dbo].[EQUIPAMIENTO] ([idEquipamiento])
GO
ALTER TABLE [dbo].[EVENTO]  WITH CHECK ADD FOREIGN KEY([idSolicitud])
REFERENCES [dbo].[SOLICITUD] ([idSolicitud])
GO
ALTER TABLE [dbo].[MANTENIMIENTO]  WITH CHECK ADD FOREIGN KEY([idEquipamiento])
REFERENCES [dbo].[EQUIPAMIENTO] ([idEquipamiento])
GO
ALTER TABLE [dbo].[ORGANIZACION]  WITH CHECK ADD FOREIGN KEY([idCliente])
REFERENCES [dbo].[CLIENTES] ([idCliente])
GO
ALTER TABLE [dbo].[PAGO]  WITH CHECK ADD FOREIGN KEY([idContratacion])
REFERENCES [dbo].[CONTRATACION] ([idContratacion])
GO
ALTER TABLE [dbo].[PARTICULAR]  WITH CHECK ADD FOREIGN KEY([idCliente])
REFERENCES [dbo].[CLIENTES] ([idCliente])
GO
ALTER TABLE [dbo].[PREPARACION]  WITH CHECK ADD FOREIGN KEY([idContratacion])
REFERENCES [dbo].[CONTRATACION] ([idContratacion])
GO
ALTER TABLE [dbo].[RESERVA_EQUIPO]  WITH CHECK ADD FOREIGN KEY([idContratacion])
REFERENCES [dbo].[CONTRATACION] ([idContratacion])
GO
ALTER TABLE [dbo].[RESERVA_EQUIPO]  WITH CHECK ADD FOREIGN KEY([idEquipamiento])
REFERENCES [dbo].[EQUIPAMIENTO] ([idEquipamiento])
GO
ALTER TABLE [dbo].[SOLICITUD]  WITH CHECK ADD FOREIGN KEY([idCliente])
REFERENCES [dbo].[CLIENTES] ([idCliente])
GO
ALTER TABLE [dbo].[TARIFA]  WITH CHECK ADD FOREIGN KEY([idTipoEquipamiento])
REFERENCES [dbo].[TIPO_EQUIPAMIENTO] ([idTipoEquipamiento])
GO
ALTER TABLE [dbo].[TRASLADO]  WITH CHECK ADD FOREIGN KEY([idDepositoOrigen])
REFERENCES [dbo].[DEPOSITO] ([idDeposito])
GO
ALTER TABLE [dbo].[TRASLADO]  WITH CHECK ADD FOREIGN KEY([idDepositoDestino])
REFERENCES [dbo].[DEPOSITO] ([idDeposito])
GO
ALTER TABLE [dbo].[TRASLADO]  WITH CHECK ADD FOREIGN KEY([idEquipamiento])
REFERENCES [dbo].[EQUIPAMIENTO] ([idEquipamiento])
GO
ALTER TABLE [dbo].[VALORACION]  WITH CHECK ADD FOREIGN KEY([idContratacion])
REFERENCES [dbo].[CONTRATACION] ([idContratacion])
GO
ALTER TABLE [dbo].[CARGO_ADICIONAL]  WITH CHECK ADD CHECK  (([importe]>=(0)))
GO
ALTER TABLE [dbo].[CONTRATACION]  WITH CHECK ADD CHECK  (([fechaFinAlquiler]>=[fechaInicioAlquiler]))
GO
ALTER TABLE [dbo].[DETALLE_ADQUISICION]  WITH CHECK ADD CHECK  (([cantidad]>=(0)))
GO
ALTER TABLE [dbo].[DETALLE_ADQUISICION]  WITH CHECK ADD CHECK  (([costoUnitario]>=(0)))
GO
ALTER TABLE [dbo].[DETALLE_CONTRATACION]  WITH CHECK ADD CHECK  (([cantidadContratada]>=(0)))
GO
ALTER TABLE [dbo].[DETALLE_CONTRATACION]  WITH CHECK ADD CHECK  (([precioUnitarioAcordado]>=(0)))
GO
ALTER TABLE [dbo].[DETALLE_DEVOLUCION]  WITH CHECK ADD CHECK  (([faltante]>=(0)))
GO
ALTER TABLE [dbo].[DETALLE_SOLICITUD]  WITH CHECK ADD CHECK  (([cantidadSolicitada]>=(0)))
GO
ALTER TABLE [dbo].[EQUIPO_POR_CANTIDAD]  WITH CHECK ADD CHECK  (([cantidadTotal]>=(0)))
GO
ALTER TABLE [dbo].[EVENTO]  WITH CHECK ADD CHECK  (([cantidadAsistentes]>=(0)))
GO
ALTER TABLE [dbo].[MANTENIMIENTO]  WITH CHECK ADD CHECK  (([costo]>=(0)))
GO
ALTER TABLE [dbo].[PAGO]  WITH CHECK ADD CHECK  (([importe]>=(0)))
GO
ALTER TABLE [dbo].[RESERVA_EQUIPO]  WITH CHECK ADD CHECK  (([fechaHasta]>=[fechaDesde]))
GO
ALTER TABLE [dbo].[TARIFA]  WITH CHECK ADD CHECK  (([fechaHasta]>=[fechaDesde]))
GO
ALTER TABLE [dbo].[TARIFA]  WITH CHECK ADD CHECK  (([precio]>=(0)))
GO
ALTER TABLE [dbo].[TRASLADO]  WITH CHECK ADD CHECK  (([idDepositoOrigen]<>[idDepositoDestino]))
GO
ALTER TABLE [dbo].[VALORACION]  WITH CHECK ADD CHECK  (([puntuacion]>=(0)))
GO

/* ============================================================
   DATOS INICIALES DE PRUEBA
   Se insertan un cliente particular, un deposito, tipos de
   equipamiento, equipos de ejemplo y sus tarifas.
   ============================================================ */

DECLARE @idCliente INT;
DECLARE @idDeposito INT;
DECLARE @idTipoCamara INT;
DECLARE @idTipoAudio INT;
DECLARE @idTipoIluminacion INT;
DECLARE @idCamara INT;
DECLARE @idParlante INT;
DECLARE @idMicrofono INT;

INSERT INTO dbo.CLIENTES (nombre, direccion, email, telefono, activo)
VALUES ('Cliente de Prueba', 'Direccion de ejemplo', 'prueba@example.com', '099000000', 1);
SET @idCliente = SCOPE_IDENTITY();

INSERT INTO dbo.PARTICULAR (idCliente, documento)
VALUES (@idCliente, '00000000');

INSERT INTO dbo.DEPOSITO (nombre, direccion)
VALUES ('Deposito Principal', 'Direccion del deposito de ejemplo');
SET @idDeposito = SCOPE_IDENTITY();

INSERT INTO dbo.TIPO_EQUIPAMIENTO (nombre, descripcion)
VALUES ('Camaras', 'Equipos de captura de video'),
       ('Audio', 'Equipos de sonido y amplificacion'),
       ('Iluminacion', 'Equipos de iluminacion para eventos');

SELECT @idTipoCamara = idTipoEquipamiento FROM dbo.TIPO_EQUIPAMIENTO WHERE nombre = 'Camaras';
SELECT @idTipoAudio = idTipoEquipamiento FROM dbo.TIPO_EQUIPAMIENTO WHERE nombre = 'Audio';
SELECT @idTipoIluminacion = idTipoEquipamiento FROM dbo.TIPO_EQUIPAMIENTO WHERE nombre = 'Iluminacion';

INSERT INTO dbo.EQUIPAMIENTO (nombre, descripcion, estado, idTipoEquipamiento, idDeposito)
VALUES ('Camara de prueba', 'Camara individual de ejemplo', 'Disponible', @idTipoCamara, @idDeposito);
SET @idCamara = SCOPE_IDENTITY();

INSERT INTO dbo.EQUIPO_INDIVIDUALIZABLE (idEquipamiento, numeroSerie, modelo, marca)
VALUES (@idCamara, 'SERIE-PRUEBA-001', 'Modelo de ejemplo', 'Marca de ejemplo');

INSERT INTO dbo.EQUIPAMIENTO (nombre, descripcion, estado, idTipoEquipamiento, idDeposito)
VALUES ('Parlantes de prueba', 'Parlantes administrados por cantidad', 'Disponible', @idTipoAudio, @idDeposito);
SET @idParlante = SCOPE_IDENTITY();

INSERT INTO dbo.EQUIPO_POR_CANTIDAD (idEquipamiento, cantidadTotal)
VALUES (@idParlante, 4);

INSERT INTO dbo.EQUIPAMIENTO (nombre, descripcion, estado, idTipoEquipamiento, idDeposito)
VALUES ('Microfonos de prueba', 'Microfonos administrados por cantidad', 'Disponible', @idTipoAudio, @idDeposito);
SET @idMicrofono = SCOPE_IDENTITY();

INSERT INTO dbo.EQUIPO_POR_CANTIDAD (idEquipamiento, cantidadTotal)
VALUES (@idMicrofono, 6);

INSERT INTO dbo.TARIFA (precio, modalidad, fechaDesde, fechaHasta, idTipoEquipamiento)
VALUES (1500.00, 'Por dia', '2026-01-01', '2099-12-31', @idTipoCamara),
       (900.00, 'Por dia', '2026-01-01', '2099-12-31', @idTipoAudio),
       (700.00, 'Por dia', '2026-01-01', '2099-12-31', @idTipoIluminacion);

PRINT N'Base de datos creada correctamente con tablas, relaciones y datos iniciales de prueba.';
GO
