-- =====================================================================
-- VentasAlmacen - esquema (solo estructura, sin datos)
-- Tablas y procedimientos almacenados. Ejecutar sobre una base vacia.
-- Uso: sqlcmd -S (local) -E -d VentasAlmacen -f 65001 -i 01-esquema.sql
-- =====================================================================

-- ===== TABLAS =====

CREATE TABLE [dbo].[almacen] (
    [codalmacen]  CHAR (2)     NOT NULL,
    [descripcion] VARCHAR (50) NULL,
    [codlocal]    CHAR (2)     NULL,
    [estado]      CHAR (1)     NULL,
    [codusuario]  VARCHAR (20) NULL,
    [fecreg]      DATETIME     NULL,
    [fecmod]      DATETIME     NULL,
    PRIMARY KEY CLUSTERED ([codalmacen] ASC)
);


GO

CREATE trigger t_almacen_insertar
on almacen
after insert
as

declare @row int
set @row = (select count(*)from almacen)

if (@row=1)
begin
update almacen set estado='A' 
end
else
begin
declare @codalmacen char(2)
set @codalmacen =( select codalmacen from inserted )
update almacen set estado='I' where codalmacen=@codalmacen
end

GO

CREATE TABLE [dbo].[AlmacenDetalle] (
    [codalmacen]   CHAR (2)     NOT NULL,
    [codproducto]  CHAR (4)     NOT NULL,
    [codcategoria] CHAR (3)     NULL,
    [codmarca]     CHAR (4)     NULL,
    [codunidad]    CHAR (2)     NULL,
    [codlocal]     CHAR (2)     NOT NULL,
    [stock]        INT          NULL,
    [preciocompra] MONEY        NULL,
    [precioventa]  MONEY        NULL,
    [codusuario]   VARCHAR (20) NULL,
    [fecreg]       DATETIME     NULL,
    [fecmod]       DATETIME     NULL,
    CONSTRAINT [pk_almacendetalle] PRIMARY KEY CLUSTERED ([codalmacen] ASC, [codproducto] ASC, [codlocal] ASC)
);


GO

create trigger T_AlmacenDetalle
on AlmacenDetalle
for insert
as
--declare @codalmacen char(2)
declare @codproducto  char(4)
declare @codcategoria char(3)
declare @codmarca char(4)
declare @codunidad char(2)
declare @codlocal char(2)
declare @fecreg datetime
declare @codusuario varchar(20)

--set @codalmacen=(select codalmacen from inserted)
set @codproducto=(select codproducto from inserted)
set @codcategoria=(select codcategoria from inserted)
set @codmarca=(select codmarca from inserted)
set @codunidad=(select codunidad from inserted)
set @codlocal=(select codlocal from inserted)
set @fecreg=(select fecreg from inserted)
set @codusuario=(select codusuario from inserted)

if exists(select 1 from Inventario where codinventario=convert(char(8),@fecreg,112) and codproducto=@codproducto
		and codcategoria=@codcategoria and codmarca=@codmarca and codunidad=@codunidad and codlocal=@codlocal)
		begin
			update Inventario set stock=0,codusuario=@codusuario,fecreg=@fecreg, fecmod=@fecreg
			where codinventario=convert(char(8),@fecreg,112) and codproducto=@codproducto
		and codcategoria=@codcategoria and codmarca=@codmarca and codunidad=@codunidad and codlocal=@codlocal
		end
		else
		begin
			insert into Inventario values(convert(char(8),@fecreg,112),@codproducto,@codcategoria,@codmarca,@codunidad,@codlocal,0,@codusuario,@fecreg,@fecreg)
		end

GO

CREATE TABLE [dbo].[categorias] (
    [codcategoria]         CHAR (3)     NOT NULL,
    [descripcioncategoria] VARCHAR (50) NULL,
    [codlocal]             CHAR (2)     NULL,
    [estado]               CHAR (1)     NULL,
    [codusuario]           VARCHAR (20) NULL,
    [fecreg]               DATETIME     NULL,
    [fecmod]               DATETIME     NULL,
    PRIMARY KEY CLUSTERED ([codcategoria] ASC)
);


GO

CREATE TABLE [dbo].[clientes] (
    [cod_cliente]    CHAR (11)     NOT NULL,
    [ruc]            CHAR (11)     NULL,
    [paterno]        VARCHAR (20)  NULL,
    [materno]        VARCHAR (20)  NULL,
    [nombres]        VARCHAR (20)  NULL,
    [razonsocial]    VARCHAR (100) NULL,
    [telefono]       VARCHAR (7)   NULL,
    [celular]        VARCHAR (9)   NULL,
    [codtipopersona] CHAR (3)      NULL,
    [DNI]            CHAR (9)      NULL,
    [domicilio]      VARCHAR (150) NULL,
    [email]          VARCHAR (50)  NULL,
    [fecreg]         DATETIME      NULL,
    [fecmod]         DATETIME      NULL,
    [codlocal]       CHAR (2)      NULL,
    [codusuario]     VARCHAR (20)  NULL,
    CONSTRAINT [pk_clientes] PRIMARY KEY CLUSTERED ([cod_cliente] ASC)
);


GO

CREATE TABLE [dbo].[DocumentoCompraCabecera] (
    [codocumento]      CHAR (2)     NOT NULL,
    [numero_serie]     CHAR (3)     NOT NULL,
    [numero_documento] CHAR (8)     NOT NULL,
    [codproveedor]     VARCHAR (11) NOT NULL,
    [ruc]              VARCHAR (11) NULL,
    [importe]          MONEY        NULL,
    [subtotal]         MONEY        NULL,
    [igv]              MONEY        NULL,
    [igv_porcentaje]   DECIMAL (18) NULL,
    [codtipopago]      CHAR (2)     NULL,
    [estado]           CHAR (1)     NULL,
    [fec_emision]      DATETIME     NULL,
    [HoraEmision]      CHAR (8)     NULL,
    [fec_reg]          DATETIME     NULL,
    [codlocal]         CHAR (2)     NOT NULL,
    [codusuario]       VARCHAR (20) NULL,
    CONSTRAINT [pk_DocumentoCompraCabecera] PRIMARY KEY CLUSTERED ([codocumento] ASC, [numero_serie] ASC, [numero_documento] ASC, [codproveedor] ASC, [codlocal] ASC)
);


GO

CREATE TABLE [dbo].[DocumentoCompraDetalle] (
    [codocumento]      CHAR (2)     NOT NULL,
    [numero_serie]     CHAR (3)     NOT NULL,
    [numero_documento] CHAR (8)     NOT NULL,
    [indice]           VARCHAR (4)  NOT NULL,
    [codproveedor]     VARCHAR (11) NOT NULL,
    [codbarras]        VARCHAR (20) NULL,
    [codmarca]         CHAR (4)     NULL,
    [codcategoria]     CHAR (3)     NULL,
    [codunidad]        CHAR (2)     NULL,
    [codproducto]      CHAR (4)     NULL,
    [cantindad]        INT          NULL,
    [preciocompra]     MONEY        NULL,
    [fec_emision]      DATETIME     NULL,
    [HoraEmision]      CHAR (8)     NULL,
    [fec_reg]          DATETIME     NULL,
    [codlocal]         CHAR (2)     NOT NULL,
    [codusuario]       VARCHAR (20) NULL,
    CONSTRAINT [pk_DocumentoCompraDetalle] PRIMARY KEY CLUSTERED ([codocumento] ASC, [numero_serie] ASC, [numero_documento] ASC, [indice] ASC, [codproveedor] ASC, [codlocal] ASC)
);


GO

create trigger InsertarProductos
on DocumentoCompraDetalle
after insert
as
begin

	declare @codbarras varchar(20)
	declare @codmarca char(4)
	declare @codcategoria char(3)
	declare @codunidad char(2)
	declare @codproducto char(4)
	declare @codlocal char(2)
	declare @preciocompra money
	declare @precioventa money
	declare @codusuario varchar(20)
	declare @stock int
	
	declare @codalmacen char(2)
	set @codalmacen=(select codalmacen from almacen where estado='A')

	set @codbarras=(select codbarras from inserted)
	set @codmarca=(select codmarca from inserted)
	set @codcategoria=(select codcategoria from inserted)
	set @codunidad=(select codunidad from inserted)
	set @codproducto=(select codproducto from inserted)
	set @codlocal=(select codlocal from inserted)
	set @preciocompra=(select preciocompra from inserted)
	set @codusuario=(select codusuario from inserted)
	set @stock=(select cantindad from inserted)

	set @precioventa=(select precioventa from productos where codproducto=@codproducto)

if exists(select 1 from AlmacenDetalle where codalmacen=@codalmacen
			and codproducto=@codproducto and codcategoria=@codcategoria
			and codmarca=@codmarca and codunidad=@codunidad
			and codlocal=@codlocal)
			begin
				update AlmacenDetalle set
				codcategoria=@codcategoria,
				codmarca=@codmarca,
				codunidad=@codunidad,
				stock=stock+@stock,
				preciocompra=@preciocompra,
				precioventa=@precioventa,
				codusuario=@codusuario,
				fecmod=(select fecmod from inserted)
				where codalmacen=@codalmacen and
						codproducto=@codproducto and
						codlocal=@codlocal
			end
			else
			begin
				insert into AlmacenDetalle values(@codalmacen,@codproducto,@codcategoria,@codmarca,@codunidad,@codlocal,@stock,@preciocompra,@precioventa,@codusuario,GETDATE(),GETDATE())
			end


end

GO

CREATE TABLE [dbo].[DocumentoVentaCabecera] (
    [codocumento]      CHAR (2)     NOT NULL,
    [numero_serie]     CHAR (3)     NOT NULL,
    [numero_documento] CHAR (8)     NOT NULL,
    [codcliente]       CHAR (11)    NOT NULL,
    [ruc]              VARCHAR (11) NULL,
    [importe]          MONEY        NULL,
    [subtotal]         MONEY        NULL,
    [igv]              MONEY        NULL,
    [igv_porcentaje]   DECIMAL (18) NULL,
    [codtipopago]      CHAR (2)     NULL,
    [estado]           CHAR (1)     NULL,
    [fec_emision]      DATETIME     NULL,
    [HoraEmision]      CHAR (8)     NULL,
    [fec_reg]          DATETIME     NULL,
    [codlocal]         CHAR (2)     NOT NULL,
    [codusuario]       VARCHAR (20) NULL,
    CONSTRAINT [pk_DocumentoVentaCabecera] PRIMARY KEY CLUSTERED ([codocumento] ASC, [numero_serie] ASC, [numero_documento] ASC, [codlocal] ASC)
);


GO

CREATE TABLE [dbo].[DocumentoVentaDetalle] (
    [codocumento]      CHAR (2)     NOT NULL,
    [numero_serie]     CHAR (3)     NOT NULL,
    [numero_documento] CHAR (8)     NOT NULL,
    [indice]           VARCHAR (4)  NOT NULL,
    [codbarras]        VARCHAR (20) NULL,
    [codmarca]         CHAR (4)     NULL,
    [codcategoria]     CHAR (3)     NULL,
    [codunidad]        CHAR (2)     NULL,
    [codproducto]      CHAR (4)     NULL,
    [cantidad]         INT          NULL,
    [precioventa]      MONEY        NULL,
    [fec_emision]      DATETIME     NULL,
    [HoraEmision]      CHAR (8)     NULL,
    [fec_reg]          DATETIME     NULL,
    [codlocal]         CHAR (2)     NOT NULL,
    [codusuario]       VARCHAR (20) NULL,
    CONSTRAINT [pk_DocumentoVentaDetalle] PRIMARY KEY CLUSTERED ([codocumento] ASC, [numero_serie] ASC, [numero_documento] ASC, [indice] ASC, [codlocal] ASC)
);


GO

CREATE trigger T_ActualizaStock
on DocumentoVentaDetalle
after insert
as
declare @codproducto char(4)
declare @cantidad int
set @codproducto=(select codproducto from inserted)
set @cantidad=(select cantidad from inserted)

update ad set ad.stock=ad.stock-@cantidad
from AlmacenDetalle ad 
inner join almacen a
on a.codalmacen=ad.codalmacen
and a.estado='A'
where ad.codproducto=@codproducto
--select*from AlmacenDetalle

GO

CREATE TABLE [dbo].[empresa] (
    [RazonSocial] VARCHAR (150) NULL,
    [ruc]         CHAR (11)     NOT NULL,
    [telefono]    VARCHAR (20)  NULL,
    [celular]     VARCHAR (9)   NULL,
    [correo]      VARCHAR (100) NULL,
    [direccion]   VARCHAR (MAX) NULL,
    PRIMARY KEY CLUSTERED ([ruc] ASC)
);


GO

CREATE TABLE [dbo].[EstadoGeneral] (
    [codestado]   CHAR (1)     NOT NULL,
    [nombrestado] VARCHAR (20) NULL,
    [codlocal]    CHAR (2)     NULL,
    [codusuario]  VARCHAR (20) NULL,
    [fecreg]      DATETIME     NULL,
    PRIMARY KEY CLUSTERED ([codestado] ASC)
);


GO

CREATE TABLE [dbo].[Inventario] (
    [codinventario] CHAR (8)     NOT NULL,
    [codproducto]   CHAR (4)     NOT NULL,
    [codcategoria]  CHAR (3)     NOT NULL,
    [codmarca]      CHAR (4)     NOT NULL,
    [codunidad]     CHAR (2)     NOT NULL,
    [codlocal]      CHAR (2)     NOT NULL,
    [stock]         INT          NULL,
    [codusuario]    VARCHAR (20) NULL,
    [fecreg]        DATETIME     NULL,
    [fecmod]        DATETIME     NULL,
    CONSTRAINT [pk_Inventario] PRIMARY KEY CLUSTERED ([codinventario] ASC, [codproducto] ASC, [codcategoria] ASC, [codmarca] ASC, [codunidad] ASC, [codlocal] ASC)
);


GO

CREATE TABLE [dbo].[marcas] (
    [codmarca]         CHAR (4)     NOT NULL,
    [descripcionmarca] VARCHAR (50) NULL,
    [codlocal]         CHAR (2)     NULL,
    [estado]           CHAR (1)     NULL,
    [codusuario]       VARCHAR (20) NULL,
    [fecreg]           DATETIME     NULL,
    [fecmod]           DATETIME     NULL,
    PRIMARY KEY CLUSTERED ([codmarca] ASC)
);


GO

CREATE TABLE [dbo].[MENU] (
    [codmenu]    CHAR (3)     NOT NULL,
    [nombremenu] VARCHAR (30) NULL,
    [nivel]      CHAR (1)     NULL,
    [url]        VARCHAR (50) NULL,
    [codusuario] VARCHAR (20) NULL,
    [codlocal]   CHAR (2)     NULL,
    [fecreg]     DATETIME     NULL,
    [fecmod]     DATETIME     NULL,
    PRIMARY KEY CLUSTERED ([codmenu] ASC)
);


GO

CREATE TABLE [dbo].[perfil] (
    [codperfil]         CHAR (2)     NOT NULL,
    [descripcionperfil] VARCHAR (50) NULL,
    [codusuario]        VARCHAR (20) NULL,
    [codlocal]          CHAR (2)     NULL,
    [estado]            CHAR (1)     NULL,
    [fecreg]            DATETIME     NULL,
    [fecmod]            DATETIME     NULL,
    PRIMARY KEY CLUSTERED ([codperfil] ASC)
);


GO

CREATE TABLE [dbo].[productos] (
    [codproducto]          CHAR (4)     NOT NULL,
    [codbarras]            VARCHAR (20) NULL,
    [descripcionproductos] VARCHAR (50) NULL,
    [concentracion]        VARCHAR (20) NULL,
    [codmarca]             CHAR (4)     NULL,
    [codcategoria]         CHAR (3)     NULL,
    [codunidad]            CHAR (2)     NULL,
    [unidadesXcodunidad]   INT          NULL,
    [estado]               CHAR (1)     NULL,
    [stockminimo]          INT          NULL,
    [stockmaximo]          INT          NULL,
    [preciocompra]         MONEY        NULL,
    [precioventa]          MONEY        NULL,
    [codlocal]             CHAR (2)     NULL,
    [codusuario]           VARCHAR (20) NULL,
    [fecreg]               DATETIME     NULL,
    [fecmod]               DATETIME     NULL,
    PRIMARY KEY CLUSTERED ([codproducto] ASC)
);


GO

CREATE TABLE [dbo].[proveedores] (
    [codproveedor] VARCHAR (11)  NOT NULL,
    [razonsocial]  VARCHAR (100) NULL,
    [direccion]    VARCHAR (100) NULL,
    [ruc]          VARCHAR (11)  NULL,
    [telefono]     VARCHAR (10)  NULL,
    [paterno]      VARCHAR (50)  NULL,
    [materno]      VARCHAR (50)  NULL,
    [nombre]       VARCHAR (25)  NULL,
    [codpersona]   CHAR (2)      NULL,
    [codlocal]     CHAR (2)      NULL,
    [correo]       VARCHAR (50)  NULL,
    [codusuario]   VARCHAR (20)  NULL,
    [fecreg]       DATETIME      NULL,
    [fecmod]       DATETIME      NULL,
    PRIMARY KEY CLUSTERED ([codproveedor] ASC)
);


GO

CREATE TABLE [dbo].[sedes] (
    [codigo]    CHAR (2)     NOT NULL,
    [Sede]      VARCHAR (50) NULL,
    [Abreviado] CHAR (3)     NULL,
    [Estado]    CHAR (1)     NULL,
    PRIMARY KEY CLUSTERED ([codigo] ASC)
);


GO

CREATE TABLE [dbo].[SerieCorrelativo] (
    [codocumento]      CHAR (2) NOT NULL,
    [numero_serie]     CHAR (3) NOT NULL,
    [numero_documento] CHAR (8) NULL,
    [codlocal]         CHAR (2) NOT NULL,
    [estado]           CHAR (1) NULL,
    [codusuario]       CHAR (8) NULL,
    [fecreg]           DATETIME NULL,
    [fecmod]           DATETIME NULL,
    CONSTRAINT [pk_SerieCorrelativo] PRIMARY KEY CLUSTERED ([codocumento] ASC, [numero_serie] ASC, [codlocal] ASC)
);


GO

CREATE TABLE [dbo].[tipodocuemntoIdentidad] (
    [coddocumento]         CHAR (2)     NOT NULL,
    [DescripcionDocumento] VARCHAR (50) NULL,
    [codusuario]           VARCHAR (20) NULL,
    [codlocal]             CHAR (2)     NULL,
    [estado]               CHAR (1)     NULL,
    [fecreg]               DATETIME     NULL,
    [fecmod]               DATETIME     NULL,
    PRIMARY KEY CLUSTERED ([coddocumento] ASC)
);


GO

CREATE TABLE [dbo].[TipoDocumento] (
    [codocumento]          CHAR (2)     NOT NULL,
    [descripcionDocumento] VARCHAR (50) NULL,
    [estado]               CHAR (1)     NULL,
    [igv]                  MONEY        NULL,
    [codlocal]             CHAR (2)     NULL,
    [fechareg]             DATETIME     NULL,
    [fecmod]               DATETIME     NULL,
    [codusuario]           VARCHAR (20) NULL,
    PRIMARY KEY CLUSTERED ([codocumento] ASC)
);


GO

CREATE TABLE [dbo].[TipoPago] (
    [codtipopago]         CHAR (2)     NOT NULL,
    [descripcionTipoPago] VARCHAR (50) NULL,
    [estado]              CHAR (1)     NULL,
    [codlocal]            CHAR (2)     NULL,
    [fecreg]              DATETIME     NULL,
    [fecmod]              DATETIME     NULL,
    [codusuario]          VARCHAR (20) NULL,
    PRIMARY KEY CLUSTERED ([codtipopago] ASC)
);


GO

CREATE TABLE [dbo].[tipopersona] (
    [codpersona]         CHAR (2)     NOT NULL,
    [descripcionpersona] VARCHAR (30) NULL,
    [codlocal]           CHAR (2)     NULL,
    [codusuario]         VARCHAR (20) NULL,
    [fecreg]             DATETIME     NULL,
    [fecmod]             DATETIME     NULL,
    PRIMARY KEY CLUSTERED ([codpersona] ASC)
);


GO

CREATE TABLE [dbo].[UnidadMedida] (
    [codunidad]               CHAR (2)     NOT NULL,
    [descripcionunidadmedida] VARCHAR (50) NULL,
    [codlocal]                CHAR (2)     NULL,
    [estado]                  CHAR (1)     NULL,
    [codusuario]              VARCHAR (20) NULL,
    [fecreg]                  DATETIME     NULL,
    [fecmod]                  DATETIME     NULL,
    PRIMARY KEY CLUSTERED ([codunidad] ASC)
);


GO

CREATE TABLE [dbo].[USUARIO_MENU] (
    [codmenu]    CHAR (3)     NOT NULL,
    [codusuario] VARCHAR (20) NOT NULL,
    [codlocal]   CHAR (2)     NOT NULL,
    [estado]     CHAR (1)     NULL,
    [usuario]    VARCHAR (20) NULL,
    [fecreg]     DATETIME     NULL,
    CONSTRAINT [pk_usuario_menu] PRIMARY KEY CLUSTERED ([codmenu] ASC, [codusuario] ASC, [codlocal] ASC)
);


GO

CREATE TABLE [dbo].[usuario_perfil] (
    [codperfil]  CHAR (2)     NOT NULL,
    [codmenu]    CHAR (3)     NOT NULL,
    [estado]     CHAR (1)     NULL,
    [codusuario] VARCHAR (20) NULL,
    [codlocal]   CHAR (2)     NULL,
    CONSTRAINT [pf_usuario_perfil] PRIMARY KEY CLUSTERED ([codperfil] ASC, [codmenu] ASC)
);


GO

CREATE TABLE [dbo].[usuarios] (
    [codusuario] VARCHAR (20)  NOT NULL,
    [codperfil]  CHAR (2)      NULL,
    [codlocal]   CHAR (2)      NULL,
    [apellidos]  VARCHAR (100) NULL,
    [nombres]    VARCHAR (100) NULL,
    [genero]     CHAR (1)      NULL,
    [estado]     CHAR (1)      NULL,
    [clave]      VARCHAR (20)  NULL,
    [fereg]      DATETIME      NULL,
    [fecmod]     DATETIME      NULL,
    PRIMARY KEY CLUSTERED ([codusuario] ASC)
);


GO

-- ===== PROCEDIMIENTOS ALMACENADOS =====

create proc [dbo].[usp_almacen_codigo]
as
select  RIGHT(ltrim(rtrim(  isnull(('00'+ CONVERT(char(2), MAX(codalmacen+1))),'01'))),2)as codalmacen from almacen

GO

CREATE proc [dbo].[usp_almacen_editar]
@codalmacen char(2), 
@descripcion varchar(50), 
@codlocal char(2), 
@estado char(1), 
@codusuario varchar(20), 
--@fecreg datetime, 
@fecmod datetime
as
update almacen set descripcion= isnull(@descripcion,descripcion),
					codlocal=ISNULL(@codlocal, codlocal),
					estado=ISNULL(@estado, estado),
					codusuario=isnull(@codusuario,codusuario),
					--fecreg=isnull(@fecreg, fecreg),
					fecmod=isnull(@fecmod,fecmod)
			where codalmacen=@codalmacen

			update almacen set estado='I' where codalmacen <>@codalmacen

			select [codalmacen], descripcion, [codlocal], [estado], [codusuario],
			convert(char(10),[fecreg],103)as xfecreg,convert(char(10), [fecmod],103)as xfecmod
			from  almacen where codalmacen=@codalmacen

GO

	create proc [dbo].[usp_almacen_insertar]
@descripcion varchar(50),
@codlocal char(2),
@estado char(1),
@codusuario varchar(20),
@fecreg datetime,
@fecmod datetime 
as

declare @codalmacen char(5)
set @codalmacen=(select  isnull(('00'+ CONVERT(char(2), MAX(codalmacen+1))),'01') from almacen)
set @codalmacen= RIGHT(Ltrim(Rtrim(@codalmacen)),2)

insert into almacen values(@codalmacen,@descripcion,@codlocal,@estado,@codusuario,@fecreg,@fecmod)

GO

create proc [dbo].[usp_almacen_lista]
as
select codalmacen, descripcion, case when estado='A' then 'Activo' else 'Inactivo'end as estado ,
convert(char(10), fecreg,103)as xfecreg, convert(char(10), fecmod,103)as xfecmod , codusuario
from almacen order by codalmacen

GO

	create proc [dbo].[usp_almacen_lista_por_codigo]
			@codalmacen char(2)
			as
			select codalmacen, descripcion, [codlocal], [estado], [codusuario], convert(char(10),[fecreg],103)as xfecreg,convert(char(10), [fecmod],103)as xfecmod
			from almacen where codalmacen=@codalmacen

GO

create proc usp_AlmacenDetalle_consulta_Stock
@codproduto char(4)
as
select ad.* from AlmacenDetalle ad
inner join almacen a on ad.codalmacen=a.codalmacen
and a.estado='A' and ad.stock>0
where ad.codproducto=@codproduto

GO

CREATE proc usp_AlmacenDetalle_lista_por_Codigo
@codalmacen char(2)
as
select a.codalmacen, a.codmarca,a.codunidad,a.codcategoria,a.codproducto, p.descripcionproductos, m.descripcionmarca,u.descripcionunidadmedida, c.descripcioncategoria,p.unidadesXcodunidad,a.stock,p.concentracion ,a.preciocompra, a.precioventa from AlmacenDetalle a
inner join productos p on a.codproducto=p.codproducto
inner join marcas m on a.codmarca=m.codmarca
inner join UnidadMedida u on a.codunidad=u.codunidad
inner join categorias c on a.codcategoria=c.codcategoria
where a.codalmacen=@codalmacen

GO

create Procedure [dbo].[USP_Backup]
--@ruta	varchar(200)
as
--print convert(varchar(2),getdate(),8)
declare @hora char(2) 


set @hora  = convert(varchar(2),getdate(),8)
 

 declare @fecha char(8) 
	set @fecha = convert(char(8),DATEADD(dd, -0,getdate()),112) --+ '-' + right(convert(char(7),getdate(),112),1)
  	   declare @ruta varchar(255) 
			
 	set @ruta = 'F:\VentasAlmacen_'+ @fecha+'.sys'
	
BACKUP DATABASE VentasAlmacen
 -- TO DISK = @ruta
  TO DISK = @ruta
   WITH INIT

GO

create proc usp_categorias_codigo
as
select  RIGHT(ltrim(rtrim(  isnull(('000'+ CONVERT(char(3), MAX(codcategoria+1))),'001'))),3)as codcategoria from categorias

GO


			create proc usp_categorias_combo_activos
			as
			select '000'as codcategoria, 'SELECCIONAR'as descripcioncategoria
			union
			select codcategoria, descripcioncategoria from categorias where estado='A'

GO

CREATE proc usp_categorias_insertar
@descripcioncategoria varchar(50),
@codlocal char(2),
@estado char(1),
@codusuario varchar(20),
@fecreg datetime,
@fecmod datetime 
as

declare @codcategoria char(6)
set @codcategoria=(select  isnull(('000'+ CONVERT(char(3), MAX(codcategoria+1))),'001') from categorias)
set @codcategoria= RIGHT(Ltrim(Rtrim(@codcategoria)),3)

insert into categorias values(@codcategoria,@descripcioncategoria,@codlocal,@estado,@codusuario,@fecreg,@fecmod)

GO

CREATE proc usp_categorias_lista
as
select codcategoria, descripcioncategoria, case when estado='A' then 'Activo' else 'Inactivo'end as estado ,
convert(char(10), fecreg,103)as xfecreg, convert(char(10), fecmod,103)as xfecmod , codusuario
from categorias order by codcategoria

GO

	create proc usp_Categorias_lista_por_codigo
			@codcategoria char(3)
			as
			select [codcategoria], [descripcioncategoria], [codlocal], [estado], [codusuario], convert(char(10),[fecreg],103)as xfecreg,convert(char(10), [fecmod],103)as xfecmod
			from categorias where codcategoria=@codcategoria

GO


CREATE proc usp_catrgorias_editar
@codcategoria char(3), 
@descripcioncategoria varchar(50), 
@codlocal char(2), 
@estado char(1), 
@codusuario varchar(20), 
--@fecreg datetime, 
@fecmod datetime
as
update categorias set descripcioncategoria= isnull(@descripcioncategoria,descripcioncategoria),
					codlocal=ISNULL(@codlocal, codlocal),
					estado=ISNULL(@estado, estado),
					codusuario=isnull(@codusuario,codusuario),
					--fecreg=isnull(@fecreg, fecreg),
					fecmod=isnull(@fecmod,fecmod)
			where codcategoria=@codcategoria

			select [codcategoria], [descripcioncategoria], [codlocal], [estado], [codusuario],
			convert(char(10),[fecreg],103)as xfecreg,convert(char(10), [fecmod],103)as xfecmod
			from  categorias where codcategoria=@codcategoria

GO

CREATE proc usp_clientes_actualizar
@cod_cliente char(11),
@xcod_cliente char(11),
@ruc char(11),
@paterno varchar(20),
@materno varchar(20),
@nombres varchar(20),
@razonsocial varchar(100),
@telefono varchar(7),
@celular varchar(9),
@codtipopersona char(3),
@DNI char(9),
@domicilio varchar(150),
@email varchar(50),
--@fecreg datetime,
@fecmod datetime,
@codlocal char(2),
@codusuario varchar(20)
 as
update clientes set
cod_cliente=ISNULL(@ruc,ruc),
ruc = ISNULL(@ruc , ruc),
paterno = ISNULL(@paterno , paterno),
materno = ISNULL(@materno , materno),
nombres = ISNULL(@nombres , nombres),
razonsocial = ISNULL(@razonsocial , razonsocial),
telefono = ISNULL(@telefono , telefono),
celular = ISNULL(@celular , celular),
codtipopersona = ISNULL(@codtipopersona , codtipopersona),
DNI = ISNULL(@DNI , DNI),
domicilio = ISNULL(@domicilio , domicilio),
email = ISNULL(@email , email),
--fecreg = ISNULL(@fecreg , fecreg),
fecmod = ISNULL(@fecmod , fecmod),
codlocal = ISNULL(@codlocal , codlocal),
codusuario = ISNULL(@codusuario , codusuario)
where
cod_cliente = @xcod_cliente

GO

CREATE proc usp_clientes_filtro
@cliente varchar(100)
as
set @cliente=ISNULL(@cliente,'')
select distinct top(10)
isnull(c.cod_cliente,'')as cod_cliente,
isnull(c.razonsocial+' '+c.cod_cliente,'')as cliente
from clientes c
where c.razonsocial like ('%'+@cliente+'%')

GO

CREATE proc usp_clientes_insertar
@cod_cliente char(11),
@ruc char(11),
@paterno varchar(20),
@materno varchar(20),
@nombres varchar(20),
@razonsocial varchar(100),
@telefono varchar(7),
@celular varchar(9),
@codtipopersona char(3),
@DNI char(9),
@domicilio varchar(150),
@email varchar(50),
@fecreg datetime,
@fecmod datetime,
@codlocal char(2),
@codusuario varchar(20)
 as
insert into clientes(cod_cliente ,ruc ,paterno ,materno ,nombres ,razonsocial ,telefono ,celular ,codtipopersona ,DNI ,domicilio ,email ,fecreg ,fecmod ,codlocal ,codusuario )
 values
(@cod_cliente ,@ruc ,
case when @paterno ='' then null else @paterno end,
case when @materno=''then null else @materno end ,
case when @nombres=''then null else @nombres end  ,
@razonsocial ,
case when @telefono=''then null else @telefono end ,
case when @celular=''then null else @celular end ,
@codtipopersona ,
case when @DNI=''then null else @DNI end ,
case when @domicilio=''then null else @domicilio end ,
case when @email=''then null else @email end ,
@fecreg ,@fecmod ,@codlocal ,@codusuario )

GO

CREATE proc usp_clientes_lista
as
select c.[cod_cliente], c.[ruc], 
isnull(c.[paterno],'')as paterno, 
isnull(c.[materno],'')as materno,
isnull(c.[nombres],'')as nombres,
c.[razonsocial], 
isnull(c.[telefono],'')as telefono, 
isnull( c.[celular],'')as celular,
c.[codtipopersona],tp.descripcionpersona, 
isnull( c.[DNI],'')as DNI,
isnull(c.[domicilio],'')as domicilio,
isnull(c.[email],'')as email,
convert(char(10),c.[fecreg],103)as fecreg,
convert(char(10),c.[fecmod],103)as fecmod,
c.[codlocal], c.[codusuario] 
from clientes c
inner join tipopersona tp
on c.codtipopersona=tp.codpersona
order by c.[razonsocial]-- desc

GO

CREATE proc usp_clientes_por_codigo
@cod_cliente char(11)
as

select c.[cod_cliente], c.[ruc], 
isnull(c.[paterno],'')as paterno, 
isnull(c.[materno],'')as materno,
isnull(c.[nombres],'')as nombres,
c.[razonsocial], 
isnull(c.[telefono],'')as telefono, 
isnull( c.[celular],'')as celular,
c.[codtipopersona],
isnull( c.[DNI],'')as DNI,
isnull(c.[domicilio],'')as domicilio,
isnull(c.[email],'')as email,
c.[fecreg],
c.[fecmod],
c.[codlocal], c.[codusuario] 
from clientes c where c.cod_cliente=@cod_cliente

GO

CREATE proc [dbo].[usp_compras_dashboard]--'12'
@mes int
as
declare /*@mes int,*/ @incremento int, @totalanual money 
--set @mes= (select MONTH(getdate()))
set @incremento=1
--select @mes
set @totalanual=(select isnull(sum(importe),0.00)as importe  from DocumentoCompraCabecera where YEAR(fec_emision)=YEAR(getdate()) and estado='A')
create table #Compras
(
mes int,
monto money,
porcentaje float
)

while @incremento<=@mes
begin
 --print @incremento
 insert into #Compras select @incremento as mes, isnull(sum(importe),0.00)as importe,case when @totalanual=0.00 then 0.00 else  round((isnull(sum(importe),0.00)/@totalanual)*100,1)end from DocumentoCompraCabecera where YEAR(fec_emision)=YEAR(getdate()) and MONTH(fec_emision)=@incremento
 set @incremento=@incremento+1
end
select mes,monto,porcentaje from #Compras

GO


create proc usp_DocumentoCompraCabecera_actualizar
@codocumento char(2),
@numero_serie char(3),
@numero_documento char(8),
@codproveedor varchar(11),
@ruc varchar(11),
@importe money,
@subtotal money,
@igv money,
@igv_porcentaje decimal,
@codtipopago char(2),
@estado char(1),
@fec_emision datetime,
@fec_reg datetime,
@codlocal char(2),
@codusuario varchar(20)
 as
update DocumentoCompraCabecera set
codproveedor = ISNULL(@codproveedor , codproveedor),
ruc = ISNULL(@ruc , ruc),
importe = ISNULL(@importe , importe),
subtotal = ISNULL(@subtotal , subtotal),
igv = ISNULL(@igv , igv),
igv_porcentaje = ISNULL(@igv_porcentaje , igv_porcentaje),
codtipopago = ISNULL(@codtipopago , codtipopago),
estado = ISNULL(@estado , estado),
fec_emision = ISNULL(@fec_emision , fec_emision),
fec_reg = ISNULL(@fec_reg , fec_reg),
codusuario = ISNULL(@codusuario , codusuario)
where
codlocal = @codlocal and 
codocumento = @codocumento and 
numero_documento = @numero_documento and 
numero_serie = @numero_serie

GO

CREATE proc usp_DocumentoCompraCabecera_consultar_por_fechas
@fechainicio char(8),
@fechafin char(8)
as
select convert(char(10), dc.fec_emision,103)as sfec_emision , upper(td.descripcionDocumento)as descripcionDocumento,dc.numero_serie+' - '+dc.numero_documento+' - '+dc.codocumento as numero_documento,
p.razonsocial,p.ruc,tp.descripcionTipoPago,dc.importe,dc.subtotal,dc.igv, case when  dc.estado ='A' then 'CANCELADO' else 'ANULADO' END as estado,dc.codocumento
from DocumentoCompraCabecera dc
inner join TipoDocumento td
on dc.codocumento=td.codocumento
inner join proveedores p
on dc.codproveedor=p.codproveedor
inner join TipoPago tp
on dc.codtipopago=tp.codtipopago 
inner join tipopersona tpe
on p.codpersona=tpe.codpersona
where CONVERT(char(8),dc.fec_emision,112)between @fechainicio and @fechafin
order by dc.fec_emision

GO

CREATE proc [dbo].[usp_DocumentoCompraCabecera_consultar_por_mes]
@año char(4),
@xmes char(2)
as
select convert(char(10), dc.fec_emision,103)as sfec_emision , upper(td.descripcionDocumento)as descripcionDocumento,dc.numero_serie+' - '+dc.numero_documento+' - '+dc.codocumento as numero_documento,
p.razonsocial,p.ruc,tp.descripcionTipoPago,dc.importe,dc.subtotal,dc.igv, case when  dc.estado ='A' then 'CANCELADO' else 'ANULADO' END as estado,dc.codocumento
from DocumentoCompraCabecera dc
inner join TipoDocumento td
on dc.codocumento=td.codocumento
inner join proveedores p
on dc.codproveedor=p.codproveedor
inner join TipoPago tp
on dc.codtipopago=tp.codtipopago 
inner join tipopersona tpe
on p.codpersona=tpe.codpersona
where YEAR(dc.fec_emision)=@año and MONTH(dc.fec_emision)=@xmes
order by dc.fec_emision

GO

  CREATE proc usp_DocumentoCompraCabecera_insertar
@codocumento char(2),
@numero_serie char(3),
@numero_documento char(8),
@codproveedor varchar(11),
@ruc varchar(11),
@importe money,
@subtotal money,
@igv money,
@igv_porcentaje decimal,
@codtipopago char(2),
@estado char(1),
@fec_emision datetime,
@HoraEmision char(8),
@fec_reg datetime,
@codlocal char(2),
@codusuario varchar(20)
 as
insert into DocumentoCompraCabecera(codocumento ,numero_serie ,numero_documento ,codproveedor ,ruc ,importe ,subtotal ,igv ,igv_porcentaje ,codtipopago ,estado ,fec_emision,HoraEmision ,fec_reg ,codlocal ,codusuario )
 values
(@codocumento ,@numero_serie ,@numero_documento ,@codproveedor ,@ruc ,@importe ,@subtotal ,@igv ,@igv_porcentaje ,@codtipopago ,@estado ,@fec_emision,@HoraEmision ,@fec_reg ,@codlocal ,@codusuario )

GO

CREATE proc [dbo].[usp_DocumentoCompraCabecera_seleccionar]
@codocumento char(2),
@numero_serie char(3),
@numero_documento char(8),
@codlocal char(2),
@ruc char(11)
as
select u.nombres+' '+ u.apellidos as cajero,tp.descripcionTipoPago as descripcionTipoPago, dc.[codocumento],td.descripcionDocumento, dc.[numero_serie], dc.[numero_documento], dc.[ruc], 
dc.[importe], dc.[subtotal], dc.[igv], dc.[igv_porcentaje], dc.[codtipopago], dc.[estado],convert(char(10), dc.[fec_emision],103)as xfec_emision, dc.[HoraEmision], dc.[fec_reg], dc.[codlocal], dc.[codusuario] 
from DocumentoCompraCabecera dc 
inner join usuarios u
on dc.codusuario=u.codusuario
inner join TipoPago tp
on dc.codtipopago=tp.codtipopago
inner join TipoDocumento td
on dc.codocumento=td.codocumento
where dc.codocumento=@codocumento and dc.numero_serie=@numero_serie and dc.numero_documento=@numero_documento and dc.estado='A' and dc.codlocal=@codlocal
and dc.ruc=@ruc

GO

create proc usp_DocumentoCompraDetalle_actualizar
@codocumento char(2),
@numero_serie char(3),
@numero_documento char(8),
@codbarras varchar(20),
@codmarca char(4),
@codcategoria char(3),
@codunidad char(2),
@codproducto char(4),
@cantindad int,
@preciocompra money,
@fec_emision datetime,
@fec_reg datetime,
@codlocal char(2),
@codusuario varchar(20)
 as
update DocumentoCompraDetalle set
codbarras = ISNULL(@codbarras , codbarras),
codmarca = ISNULL(@codmarca , codmarca),
codcategoria = ISNULL(@codcategoria , codcategoria),
codunidad = ISNULL(@codunidad , codunidad),
codproducto = ISNULL(@codproducto , codproducto),
cantindad = ISNULL(@cantindad , cantindad),
preciocompra = ISNULL(@preciocompra , preciocompra),
fec_emision = ISNULL(@fec_emision , fec_emision),
fec_reg = ISNULL(@fec_reg , fec_reg),
codusuario = ISNULL(@codusuario , codusuario)
where
codlocal = @codlocal and 
codocumento = @codocumento and 
numero_documento = @numero_documento and 
numero_serie = @numero_serie

GO

CREATE proc usp_DocumentoCompraDetalle_insertar
@codocumento char(2),
@numero_serie char(3),
@numero_documento char(8),
@indice varchar(4),
@codproveedor varchar(11),
@codbarras varchar(20),
@codmarca char(4),
@codcategoria char(3),
@codunidad char(2),
@codproducto char(4),
@cantindad int,
@preciocompra money,
@fec_emision datetime,
@HoraEmision char(8),
@fec_reg datetime,
@codlocal char(2),
@codusuario varchar(20)
 as
insert into DocumentoCompraDetalle(codocumento ,numero_serie ,numero_documento ,indice,codproveedor, codbarras ,codmarca ,codcategoria ,codunidad ,codproducto ,cantindad ,preciocompra ,fec_emision,HoraEmision ,fec_reg ,codlocal ,codusuario )
 values
				(@codocumento ,@numero_serie ,@numero_documento,@indice,@codproveedor ,@codbarras ,@codmarca ,@codcategoria ,@codunidad ,@codproducto ,@cantindad ,@preciocompra ,@fec_emision,@HoraEmision ,@fec_reg ,@codlocal ,@codusuario )

GO

CREATE proc [dbo].[usp_DocumentoCompraDetalle_seleccionar]
@codocumento char(2),
@numero_serie char(3),
@numero_documento char(8),
@codlocal char(2),
@ruc char(11)
as
select p.codproducto,dd.cantindad, p.descripcionproductos+' '+um.descripcionunidadmedida+' '+ p.concentracion as producto, m.descripcionmarca, dd.preciocompra from productos p
inner join marcas m
on p.codmarca=m.codmarca
inner join DocumentoCompraDetalle dd
on dd.codproducto=p.codproducto
inner join DocumentoCompraCabecera dc
on dc.codocumento+dc.numero_serie+dc.numero_documento=
   dd.codocumento+dd.numero_serie+dd.numero_documento
inner join UnidadMedida um
on dd.codunidad=um.codunidad
where dd.numero_serie=@numero_serie and dd.numero_documento=@numero_documento and dd.codocumento=@codocumento and dd.codlocal=@codlocal
and dd.codproveedor=@ruc
order by dd.indice

GO

create proc usp_DocumentoCompraVentaCabecera_Dashboard
@año char(4),
@mes int
as
select 'documentosventas'as descripcion, count(*)as totales from DocumentoVentaCabecera where estado='A'
and YEAR(fec_emision)=@año and MONTH(fec_emision)=@mes
union
select 'documentoscompras'as descripcion, count(*)as totales from DocumentoCompraCabecera where estado='A'
and YEAR(fec_emision)=@año and MONTH(fec_emision)=@mes

GO

	CREATE proc [dbo].[usp_DocumentoVentaCabecera_consultar_por_fechas]
@fechainicio char(8),
@fechafin char(8)
as
select convert(char(10), dc.fec_emision,103)as sfec_emision , upper(td.descripcionDocumento)as descripcionDocumento,dc.numero_serie+' - '+dc.numero_documento+' - '+dc.codocumento+' - '+dc.codlocal as numero_documento,
c.razonsocial, u.nombres+' '+u.apellidos as usuario, tp.descripcionTipoPago,dc.importe,dc.subtotal,dc.igv, case when  dc.estado ='A' then 'CANCELADO' else 'ANULADO' END as estado,dc.codocumento
from DocumentoVentaCabecera dc
inner join TipoDocumento td
on dc.codocumento=td.codocumento
inner join clientes c
on dc.codcliente=c.cod_cliente
inner join TipoPago tp
on dc.codtipopago=tp.codtipopago 
inner join usuarios u
on u.codusuario=dc.codusuario
where CONVERT(char(8),dc.fec_emision,112)between @fechainicio and @fechafin
order by dc.fec_emision

GO

	create proc [dbo].[usp_DocumentoVentaCabecera_consultar_por_mes]
@año char(4),
@xmes char(2)
as
select convert(char(10), dc.fec_emision,103)as sfec_emision , upper(td.descripcionDocumento)as descripcionDocumento,dc.numero_serie+' - '+dc.numero_documento+' - '+dc.codocumento+' - '+dc.codlocal as numero_documento,
c.razonsocial, u.nombres+' '+u.apellidos as usuario, tp.descripcionTipoPago,dc.importe,dc.subtotal,dc.igv, case when  dc.estado ='A' then 'CANCELADO' else 'ANULADO' END as estado,dc.codocumento
from DocumentoVentaCabecera dc
inner join TipoDocumento td
on dc.codocumento=td.codocumento
inner join clientes c
on dc.codcliente=c.cod_cliente
inner join TipoPago tp
on dc.codtipopago=tp.codtipopago 
inner join usuarios u
on u.codusuario=dc.codusuario
where YEAR(dc.fec_emision)=@año and MONTH(dc.fec_emision)=@xmes
order by dc.fec_emision

GO

create proc [dbo].[usp_DocumentoVentaCabecera_insertar]
@codocumento char(2),
@numero_serie char(3),
@numero_documento char(8),
@codcliente varchar(11),
@ruc varchar(11),
@importe money,
@subtotal money,
@igv money,
@igv_porcentaje decimal,
@codtipopago char(2),
@estado char(1),
@fec_emision datetime,
@HoraEmision char(8),
@fec_reg datetime,
@codlocal char(2),
@codusuario varchar(20)
 as
insert into DocumentoVentaCabecera(codocumento ,numero_serie ,numero_documento ,codcliente ,ruc ,importe ,subtotal ,igv ,igv_porcentaje ,codtipopago ,estado ,fec_emision,HoraEmision ,fec_reg ,codlocal ,codusuario )
 values
(@codocumento ,@numero_serie ,@numero_documento ,@codcliente ,@ruc ,@importe ,@subtotal ,@igv ,@igv_porcentaje ,@codtipopago ,@estado ,@fec_emision,@HoraEmision ,@fec_reg ,@codlocal ,@codusuario )

GO

CREATE proc [dbo].[usp_DocumentoVentaCabecera_seleccionar]
@codocumento char(2),
@numero_serie char(3),
@numero_documento char(8),
@codlocal char(2)
as
select u.nombres+' '+ u.apellidos as cajero, UPPER(c.razonsocial) as cliente,tp.descripcionTipoPago as descripcionTipoPago, dc.[codocumento],td.descripcionDocumento, dc.[numero_serie], dc.[numero_documento], dc.[codcliente], dc.[ruc], 
dc.[importe], dc.[subtotal], dc.[igv], dc.[igv_porcentaje], dc.[codtipopago], dc.[estado],convert(char(10), dc.[fec_emision],103)as xfec_emision, FORMAT(CONVERT(datetime, dc.fec_reg), 'hh:mm:ss tt')+' '+RIGHT(CONVERT(VARCHAR(50), dc.fec_reg, 109), 2) as HoraEmision, dc.[fec_reg], dc.[codlocal], dc.[codusuario] 
from DocumentoVentaCabecera dc 
inner join usuarios u
on dc.codusuario=u.codusuario
inner join clientes c
on dc.codcliente=c.cod_cliente
inner join TipoPago tp
on dc.codtipopago=tp.codtipopago
inner join TipoDocumento td
on dc.codocumento=td.codocumento
where dc.codocumento=@codocumento and dc.numero_serie=@numero_serie and dc.numero_documento=@numero_documento and dc.estado='A' and dc.codlocal=@codlocal

GO

CREATE proc [dbo].[usp_DocumentoVentaDetalle_insertar]
@codocumento char(2),
@numero_serie char(3),
@numero_documento char(8),
@indice varchar(4),
@codbarras varchar(20),
@codmarca char(4),
@codcategoria char(3),
@codunidad char(2),
@codproducto char(4),
@cantidad int,
@precioventa money,
@fec_emision datetime,
@HoraEmision char(8),
@fec_reg datetime,
@codlocal char(2),
@codusuario varchar(20)
 as
insert into DocumentoVentaDetalle(codocumento ,numero_serie ,numero_documento ,indice, codbarras ,codmarca ,codcategoria ,codunidad ,codproducto ,cantidad ,precioventa ,fec_emision,HoraEmision ,fec_reg ,codlocal ,codusuario )
 values      	(@codocumento ,@numero_serie ,@numero_documento,@indice ,@codbarras ,@codmarca ,@codcategoria ,@codunidad ,@codproducto ,@cantidad ,@precioventa,@fec_emision,@HoraEmision ,@fec_reg ,@codlocal ,@codusuario )

GO

CREATE proc usp_DocumentoVentaDetalle_seleccionar
@codocumento char(2),
@numero_serie char(3),
@numero_documento char(8),
@codlocal char(2)
as
select p.codproducto,dd.cantidad, p.descripcionproductos+' '+m.descripcionmarca+' '+p.concentracion as producto,dd.precioventa from productos p
inner join marcas m
on p.codmarca=m.codmarca
inner join DocumentoVentaDetalle dd
on dd.codproducto=p.codproducto
inner join DocumentoVentaCabecera dc
on dc.codocumento+dc.numero_serie+dc.numero_documento=
   dd.codocumento+dd.numero_serie+dd.numero_documento
where dd.numero_serie=@numero_serie and dd.numero_documento=@numero_documento and dd.codocumento=@codocumento and dd.codlocal=@codlocal
order by dd.indice

GO

create proc usp_empresa_cabecera
as
select [RazonSocial], [ruc], [telefono], [celular], [correo], [direccion] from empresa

GO

CREATE proc usp_EstadoGeneral_combo
as
select '0'as codestado, 'SELECCIONAR'as nombrestado
union
select codestado, nombrestado from EstadoGeneral

GO

CREATE proc usp_genera_serieCorrelativo
@codocumento char(2),
@numero_serie char(3),
@numero_documento char(8),
@codlocal char(2)
as
declare @xnumero_documento int

declare @_codocumento char(2)
declare @_numero_serie char(3)
declare @_numero_documento char(8)
declare @_codlocal char(2)

set @_codocumento=(select codocumento from SerieCorrelativo where codocumento=@codocumento and numero_serie=@numero_serie and numero_documento=@numero_documento and codlocal=@codlocal)
set @_numero_serie=(select numero_serie from SerieCorrelativo where codocumento=@codocumento and numero_serie=@numero_serie and numero_documento=@numero_documento and codlocal=@codlocal)
set @_codlocal=(select codlocal from SerieCorrelativo where codocumento=@codocumento and numero_serie=@numero_serie and numero_documento=@numero_documento and codlocal=@codlocal)

set @xnumero_documento= CONVERT(int,(select numero_documento from SerieCorrelativo where codocumento=@codocumento and numero_serie=@numero_serie and numero_documento=@numero_documento and codlocal=@codlocal))

set @xnumero_documento+=1

update SerieCorrelativo set numero_documento=RIGHT(('0000000'+cast(@xnumero_documento as varchar(8))),8) where @codocumento=@_codocumento and numero_serie=@_numero_serie
																											and codlocal=@_codlocal

GO

create proc usp_Inventario_diario_generar
as
declare @codproducto char(4)
declare @codcategoria char(3)
declare @codmarca char(4)
declare @codunidad char(2)
declare @codlocal char(2)
declare @stock int

declare Activa_cursor cursor for
select ad.[codproducto], ad.[codcategoria], ad.[codmarca], ad.[codunidad], ad.[codlocal], 
		ad.[stock] from AlmacenDetalle ad
		inner join almacen a on ad.codalmacen=a.codalmacen and a.estado='A'

		open Activa_cursor
	fetch next from Activa_cursor into
	@codproducto,@codcategoria,@codmarca,@codunidad,@codlocal,@stock
	 while @@Fetch_Status=0
	 begin
		if exists(select * from Inventario where codinventario=(select convert(char(8), GETDATE(),112)) and codproducto=@codproducto )
		begin
			update Inventario set stock=@stock where codinventario=(select convert(char(8), GETDATE(),112))and codproducto=@codproducto
		end
		else
		begin
			insert into Inventario values((select convert(char(8), GETDATE(),112)),@codproducto,@codcategoria,@codmarca,@codunidad,@codlocal,@stock,'12345678',GETDATE(),GETDATE())
		end
		Fetch Next From Activa_cursor 
		Into @codproducto,@codcategoria,@codmarca,@codunidad,@codlocal,@stock
	  end
	 CLOSE Activa_cursor
	 DeAllocate Activa_cursor

GO

CREATE proc usp_inventario_seleccionar_por_Fecha
@codinventario char(8)
as
select i.[codinventario], i.[codproducto],p.descripcionproductos,m.descripcionmarca,u.descripcionunidadmedida+' x '+convert(varchar(4), p.unidadesXcodunidad) as descripcionunidadmedida, i.[codcategoria], i.[codmarca], i.[codunidad], i.[codlocal], i.[stock],ISNULL(dc.cantindad,0)as entradas,ISNULL(dd.cantidad,0) as salidas, i.[codusuario], i.[fecreg], i.[fecmod] 
from Inventario i
left join DocumentoVentaDetalle dd
on i.codinventario+i.codproducto=convert(char(8),dd.fec_emision,112)+dd.codproducto
left join DocumentoCompraDetalle dc
on i.codinventario+i.codproducto=convert(char(8),dc.fec_emision,112)+dc.codproducto
inner join productos p
on i.codproducto=p.codproducto
inner join marcas m
on i.codmarca=m.codmarca
inner join UnidadMedida u
on i.codunidad=u.codunidad
where i.codinventario=@codinventario
order by i.codproducto

GO

create proc [dbo].[usp_marcas_codigo]
as
select  RIGHT(ltrim(rtrim(  isnull(('0000'+ CONVERT(char(4), MAX(codmarca+1))),'0001'))),4)as codmarca from marcas

GO

	CREATE proc [dbo].[usp_marcas_combo_activos]
			as
			select '0000'as codmarca, 'SELECCIONAR'as descripcionmarca
			UNION
			select codmarca, descripcionmarca from marcas

GO

			CREATE proc [dbo].[usp_marcas_editar]
@codmarca char(4), 
@descripcionmarca varchar(50), 
@codlocal char(2), 
@estado char(1), 
@codusuario varchar(20), 
--@fecreg datetime, 
@fecmod datetime
as
update marcas set descripcionmarca= isnull(@descripcionmarca,descripcionmarca),
					codlocal=ISNULL(@codlocal, codlocal),
					estado=ISNULL(@estado, estado),
					codusuario=isnull(@codusuario,codusuario),
					--fecreg=isnull(@fecreg, fecreg),
					fecmod=isnull(@fecmod,fecmod)
			where codmarca=@codmarca

			select [codmarca], [descripcionmarca], [codlocal], [estado], [codusuario],
			convert(char(10),[fecreg],103)as xfecreg,convert(char(10), [fecmod],103)as xfecmod
			from  marcas where codmarca=@codmarca

GO

create proc [dbo].[usp_marcas_insertar]
@descripcionmarca varchar(50),
@codlocal char(2),
@estado char(1),
@codusuario varchar(20),
@fecreg datetime,
@fecmod datetime 
as

declare @codmarca char(7)
set @codmarca=(select  isnull(('0000'+ CONVERT(char(4), MAX(codmarca+1))),'0001') from marcas)
set @codmarca= RIGHT(Ltrim(Rtrim(@codmarca)),4)

insert into marcas values(@codmarca,@descripcionmarca,@codlocal,@estado,@codusuario,@fecreg,@fecmod)

GO

create proc [dbo].[usp_marcas_lista]
as
select codmarca, descripcionmarca, case when estado='A' then 'Activo' else 'Inactivo'end as estado ,
convert(char(10), fecreg,103)as xfecreg, convert(char(10), fecmod,103)as xfecmod , codusuario
from marcas order by codmarca

GO

	create proc [dbo].[usp_marcas_lista_por_codigo]
			@codmarca char(4)
			as
			select [codmarca], [descripcionmarca], [codlocal], [estado], [codusuario], convert(char(10),[fecreg],103)as xfecreg,convert(char(10), [fecmod],103)as xfecmod
			from marcas where codmarca=@codmarca

GO

CREATE proc [dbo].[usp_menu_listahijo_local]
@codusuario varchar(20),
@codlocal char(2),
@codperfil char(2)
as
select up.codmenu,m.nombremenu, m.nivel,m.url,up.estado, u.codusuario  from usuarios u
inner join usuario_perfil up
on u.codperfil=up.codperfil
inner join MENU m
on up.codmenu=m.codmenu
and u.codusuario=@codusuario and m.nivel='2'
and up.codperfil=@codperfil
and up.codlocal=@codlocal

GO


create proc [dbo].[usp_menu_listaHijo_local_permisos]
@codlocal char(2)
as
select codmenu,nombremenu,nivel,isnull(url,'')as url, codlocal from menu 
where nivel='2' and codlocal=@codlocal order by codmenu

GO

create proc usp_menu_listaPadre_local
@codlocal char(2)
as
select codmenu,nombremenu,nivel,isnull(url,'')as url, codlocal from menu 
where nivel='1' and codlocal=@codlocal order by codmenu

GO

CREATE proc usp_perfil_codigo
as
select  RIGHT(ltrim(rtrim(  isnull(('00'+ CONVERT(char(2), MAX(codperfil+1))),'01'))),2)as codperfil from perfil

GO

CREATE proc [dbo].[usp_perfil_combo]
as
select '00'as codperfil, 'SELECCIONAR'AS descripcionperfil
union
select codperfil, descripcionperfil from perfil where estado='A'

GO

			CREATE proc [dbo].[usp_perfil_editar]
@codperfil char(2), 
@descripcionperfil varchar(50), 
@codlocal char(2), 
@estado char(1), 
@codusuario varchar(20), 
--@fecreg datetime, 
@fecmod datetime
as
update perfil set descripcionperfil= isnull(@descripcionperfil,descripcionperfil),
					codlocal=ISNULL(@codlocal, codlocal),
					estado=ISNULL(@estado, estado),
					codusuario=isnull(@codusuario,codusuario),
					--fecreg=isnull(@fecreg, fecreg),
					fecmod=isnull(@fecmod,fecmod)
			where codperfil=@codperfil

			select codperfil, descripcionperfil, [codlocal], [estado], [codusuario],
			convert(char(10),[fecreg],103)as xfecreg,convert(char(10), [fecmod],103)as xfecmod
			from  perfil where codperfil=@codperfil

GO

CREATE proc [dbo].[usp_perfil_insertar]
@descripcionperfil varchar(50),
@codlocal char(2),
@estado char(1),
@codusuario varchar(20),
@fecreg datetime,
@fecmod datetime 
as

declare @codperfil char(4)
set @codperfil=(select  isnull(('00'+ CONVERT(char(2), MAX(codperfil+1))),'01') from perfil)
set @codperfil= RIGHT(Ltrim(Rtrim(@codperfil)),2)

--select @codperfil

insert into perfil values(@codperfil,@descripcionperfil,@codusuario,@codlocal,@estado,@fecreg,@fecmod)

exec [usp_usuario_perfil_generar]@codperfil,@codusuario,@codlocal

GO

create proc usp_perfil_lista
as
select codperfil,descripcionperfil,codusuario,codlocal,estado,
convert(char(10),fecreg,103)as xfecreg,convert(char(10), fecmod,103)as xfecmod from perfil

GO

create proc [dbo].[usp_perfil_lista_por_codigo]
			@codperfil char(2)
			as
			select codperfil, descripcionperfil, [codlocal], [estado], [codusuario], convert(char(10),[fecreg],103)as xfecreg,convert(char(10), [fecmod],103)as xfecmod
			from perfil where codperfil=@codperfil

GO

CREATE proc [dbo].[usp_productos_buscar_por_codigo_agregar_carrito]
@codproducto varchar(20)
as

select p.codproducto,isnull(p.codbarras,'')as codbarras, isnull(p.descripcionproductos+' Marca '+m.descripcionmarca+' '+p.concentracion+' '+u.descripcionunidadmedida+' '+convert(varchar(3),p.unidadesXcodunidad) ,' ')as producto,
m.descripcionmarca, p.preciocompra, m.codmarca,u.codunidad,c.codcategoria

from productos p
inner join marcas m on p.codmarca=m.codmarca
inner join UnidadMedida u on p.codunidad=u.codunidad
inner join categorias c on p.codcategoria=c.codcategoria
where p.codbarras=@codproducto or p.codproducto=@codproducto

GO

CREATE proc [dbo].[usp_productos_buscar_por_codigo_agregar_carrito_Ventas]
@codproducto varchar(20)
as

select p.codproducto,isnull(p.codbarras,'')as codbarras, isnull(p.descripcionproductos+' Marca '+m.descripcionmarca+' '+p.concentracion+' '+u.descripcionunidadmedida+' '+convert(varchar(3),p.unidadesXcodunidad) ,' ')as producto,
m.descripcionmarca, p.precioventa, m.codmarca,u.codunidad,c.codcategoria

from productos p
inner join marcas m on p.codmarca=m.codmarca
inner join UnidadMedida u on p.codunidad=u.codunidad
inner join categorias c on p.codcategoria=c.codcategoria
inner join AlmacenDetalle ad on p.codproducto+p.codcategoria+p.codmarca+p.codunidad+p.codlocal=
							ad.codproducto+ad.codcategoria+ad.codmarca+ad.codunidad+ad.codlocal
where p.codbarras=@codproducto or p.codproducto=@codproducto
and ad.stock>0

GO

create proc usp_productos_editar
@codproducto char(4),
@codbarras varchar(20),
@descripcionproductos varchar(50),
@concentracion varchar(20),
@codmarca char(4),
@codcategoria char(3),
@codunidad char(2),
@unidadesXcodunidad int,
@estado char(1),
@stockminimo int,
@stockmaximo int,
@preciocompra money,
@precioventa money,
@codlocal char(2),
@codusuario varchar(20),
--@fecreg datetime,
@fecmod datetime
as
update productos set	codbarras =ISNULL(@codbarras,codbarras),
						descripcionproductos=ISNULL(@descripcionproductos,descripcionproductos),
						concentracion=ISNULL(@concentracion,concentracion),
						codmarca=ISNULL(@codmarca,codmarca),
						codcategoria=ISNULL(@codcategoria,codcategoria),
						codunidad=ISNULL(@codunidad,codunidad),
						unidadesXcodunidad=ISNULL(@unidadesXcodunidad,unidadesXcodunidad),
						estado=ISNULL(@estado,estado),
						stockminimo=ISNULL(@stockminimo,stockminimo),
						stockmaximo=ISNULL(@stockmaximo,stockmaximo),
						preciocompra=ISNULL(@preciocompra,preciocompra),
						precioventa=ISNULL(@precioventa,precioventa),
						codlocal=ISNULL(@codlocal,codlocal),
						codusuario=ISNULL(@codusuario,codusuario),
						fecmod=ISNULL(@fecmod,fecmod)
			where codproducto=@codproducto

			select [codproducto], [codbarras], [descripcionproductos], [concentracion], [codmarca], [codcategoria], [codunidad], [unidadesXcodunidad], [estado], [stockminimo], [stockmaximo], [preciocompra], [precioventa], [codlocal], [codusuario], [fecreg], [fecmod]
			from productos where codproducto=@codproducto

GO

CREATE proc usp_productos_filtro_compra
@producto varchar(200)
as
set @producto=ISNULL(@producto,'')
select distinct top(10)
isnull(p.codproducto,'')as codproducto,
isnull(p.descripcionproductos+' Marca '+m.descripcionmarca+' '+p.concentracion+' '+u.descripcionunidadmedida+' '+convert(varchar(3),p.unidadesXcodunidad)+' '+p.codproducto ,' ')as producto
from productos p
inner join marcas m on p.codmarca=m.codmarca
inner join UnidadMedida u on p.codunidad=u.codunidad
where 
p.descripcionproductos+' '+m.descripcionmarca+' '+p.concentracion+' '+u.descripcionunidadmedida+' '+convert(varchar(3),p.unidadesXcodunidad) like ('%'+@producto+'%')

GO

CREATE proc [dbo].[usp_productos_filtro_venta]--'LEJI'
@producto varchar(200)
as
set @producto=ISNULL(@producto,'')
select distinct top(10)
isnull(p.codproducto,'')as codproducto,
isnull(p.descripcionproductos+' Marca '+m.descripcionmarca+' '+p.concentracion+' '+u.descripcionunidadmedida+' '+convert(varchar(3),p.unidadesXcodunidad)+' -STOCK '+ convert(varchar(4),ad.stock)+'- '+p.codproducto ,' ')as producto
from productos p
inner join marcas m on p.codmarca=m.codmarca
inner join UnidadMedida u on p.codunidad=u.codunidad
inner join AlmacenDetalle ad on ad.codproducto+ad.codcategoria+ad.codmarca+ad.codunidad+ad.codlocal
								=p.codproducto+p.codcategoria+p.codmarca+p.codunidad+p.codlocal
inner join almacen a on a.codalmacen=ad.codalmacen

where 
p.descripcionproductos+' '+m.descripcionmarca+' '+p.concentracion+' '+u.descripcionunidadmedida+' '+convert(varchar(3),p.unidadesXcodunidad) like ('%'+@producto+'%')
and ad.stock>0 and a.estado='A'

GO

CREATE proc usp_productos_insertar
@codbarras varchar(20),
@descripcionproductos varchar(50),
@concentracion varchar(20),
@codmarca char(4),
@codcategoria char(3),
@codunidad char(2),
@unidadesXcodunidad int,
@estado char(1),
@stockminimo int,
@stockmaximo int,
@preciocompra money,
@precioventa money,
@codlocal char(2),
@codusuario varchar(20),
@fecreg datetime,
@fecmod datetime
as

declare @codproducto char(7)
set @codproducto=(select isnull(('0000'+convert(char(4),max(codproducto+1))),'0001')from productos)
set @codproducto=RIGHT(ltrim(rtrim(@codproducto)),4)

insert into productos values(@codproducto,@codbarras,@descripcionproductos,@concentracion,@codmarca,@codcategoria,@codunidad,@unidadesXcodunidad,@estado,@stockminimo,@stockmaximo,@preciocompra,@precioventa,@codlocal,@codusuario,@fecreg,@fecmod )

GO

CREATE proc usp_productos_lista
as
select p.codproducto,p.descripcionproductos, m.descripcionmarca,u.descripcionunidadmedida,p.estado, p.unidadesXcodunidad, p.concentracion,p.stockminimo,p.stockmaximo,p.preciocompra,p.precioventa
,p.codbarras ,p.codmarca,p.codcategoria,p.codunidad, p.codlocal, convert(char(10), p.fecreg,103)as xfecreg, convert(char(10),p.fecmod,103)as xfecmod
from productos p
inner join marcas m on p.codmarca=m.codmarca
inner join UnidadMedida u on p.codunidad=u.codunidad

GO

create proc usp_productos_stock_carrito
@codproducto char(4)
as
select ad.[codalmacen], ad.[codproducto], ad.[codcategoria], ad.[codmarca], ad.[codunidad], ad.[codlocal],ad.[stock], ad.[preciocompra], ad.[precioventa], ad.[codusuario],ad.[fecreg], ad.[fecmod] from AlmacenDetalle ad
inner join almacen a
on a.codalmacen=ad.codalmacen
where a.estado='A'
and ad.codproducto=@codproducto

GO

CREATE proc usp_proveedores_consultar_por_ruc
@ruc varchar(11)
as
select isnull(p.[codproveedor],'')as codproveedor, isnull(p.[razonsocial],'')as razonsocial, isnull(p.[direccion],'')as direccion, 
	   isnull(p.[ruc],'')as ruc, isnull(p.[telefono],'')as telefono, isnull(p.[paterno],'')as paterno,isnull(p.[materno],'')as materno,
	   isnull(p.[nombre],'')as nombre, isnull(p.[codpersona],'')codpersona, isnull(p.[codlocal],'')as codlocal, isnull(p.[correo],'')as correo,
	   isnull(p.[codusuario],'')as codusuario, p.[fecreg], p.[fecmod],tp.descripcionpersona from proveedores p
	   inner join tipopersona tp
	   on p.codpersona=tp.codpersona
	   	   where ruc=@ruc

GO

			CREATE proc usp_proveedores_editar
@xcodproveedor varchar(11),
@codproveedor varchar(11),
@razonsocial varchar(100),
@direccion varchar(100),
@ruc varchar(11),
@telefono varchar(10),
@paterno varchar(50),
@materno varchar(50),
@nombre varchar(25),
@codpersona char(2),
@codlocal char(2),
@correo varchar(50),
@codusuario varchar(20),
--@fecreg datetime,
@fecmod datetime
 as
update proveedores set
codproveedor= ISNULL(@xcodproveedor , codproveedor),
razonsocial = ISNULL(@razonsocial , razonsocial),
direccion = ISNULL(@direccion , direccion),
ruc = ISNULL(@ruc , ruc),
telefono = ISNULL(@telefono , telefono),
paterno = ISNULL(@paterno , paterno),
materno = ISNULL(@materno , materno),
nombre = ISNULL(@nombre , nombre),
codpersona = ISNULL(@codpersona , codpersona),
codlocal = ISNULL(@codlocal , codlocal),
correo = ISNULL(@correo , correo),
codusuario = ISNULL(@codusuario , codusuario),
--fecreg = ISNULL(@fecreg , fecreg),
fecmod = ISNULL(@fecmod , fecmod)
where
codproveedor = @codproveedor 
select  isnull([codproveedor],'')as codproveedor, isnull([razonsocial],'')as razonsocial, isnull([direccion],'')as direccion
,isnull( [ruc],'')as ruc, isnull([telefono],'')as telefono, isnull([paterno],'')as paterno, isnull([materno],'')materno,
isnull([nombre],'')as nombre,isnull([codpersona],'')as codpersona, isnull([codlocal],'')as codlocal, isnull([correo],'')as correo
,isnull( [codusuario],'')as codusuario from proveedores where codproveedor=@codproveedor

GO

CREATE proc usp_proveedores_filtro
@proveedor varchar(100)
as
set @proveedor=ISNULL(@proveedor,'')
select distinct top(10)
isnull(p.codproveedor,'')as codproveedor,
isnull(p.razonsocial+' '+p.codproveedor,' ')as razonsocial
from proveedores p
where p.razonsocial like ('%'+@proveedor+'%')

GO

			create proc usp_proveedores_insertar
			@codproveedor varchar(11),
			@razonsocial varchar(100),
			@direccion varchar(100),
			@ruc varchar(11),
			@telefono varchar(10),
			@paterno varchar(50),
			@materno varchar(50),
			@nombre varchar(25),
			@codpersona char(2),
			@codlocal char(2),
			@correo varchar(50),
			@codusuario varchar(20),
			@fecreg datetime,
			@fecmod datetime
			as
			insert into proveedores values(@codproveedor,@razonsocial,@direccion,@ruc,@telefono,@paterno,@materno,@nombre,@codpersona,@codlocal,@correo,@codusuario,@fecreg,@fecmod)

GO

create proc usp_proveedores_lista
			as
			select p.[codproveedor],p.[razonsocial],convert(char(10), p.[fecreg],103)as xfecreg ,p.[telefono], p.[correo],tp.descripcionpersona,
			p.[direccion], p.[ruc],  p.[paterno], p.[materno], p.[nombre], p.[codpersona], p.[codlocal], p.[codusuario], p.[fecmod] from proveedores p
			inner join tipopersona tp
			on p.codpersona=tp.codpersona order by p.fecreg

GO

CREATE proc [dbo].[usp_Reporte_Anual_Compras]
@xaño int,
@xaño2 int,
@cantidadAños int
as
/*declare @año int
declare @año2 int*/
set @xaño=@xaño-@cantidadAños
set @xaño2=@xaño2

declare @tabla table
(
año char(4),
importe money
)

while @xaño2>=@xaño
begin

	if not exists(select 1 from DocumentoCompraCabecera where estado='A'and YEAR(fec_emision)=convert(char(4),@xaño2)  group by YEAR(fec_emision))
	begin 
	insert into @tabla values(@xaño2,0.00)
	end
	else
	begin 
	insert into @tabla   select YEAR(fec_emision)as año, sum(importe)as importe from DocumentoCompraCabecera where estado='A'
	and YEAR(fec_emision)=convert(char(4),@xaño2)  group by YEAR(fec_emision)
	end

set	@xaño2=@xaño2-1
end

--select*from @tabla
declare @total money
set @total=(select sum(importe)from  @tabla)
select *,Round( (sum(importe)*100)/nullif(cast((select sum(importe) from @tabla)as float),0),2)as porcentaje  from @tabla group by año, importe order by año desc

GO

CREATE proc [dbo].[usp_Reporte_Anual_Compras_Ventas_Graficos]
@xaño int,
@xaño2 int,
@cantidadAños int
as
/*declare @año int
declare @año2 int*/
set @xaño=@xaño-@cantidadAños
set @xaño2=@xaño2
------------------------------------------------------------------------------------------------------------------------------------------------------------
declare @tabla table
(
xañoCompras int,
importeCompras money
)

declare @tabla2 table
(
xañoVentas int,
importeVentas money
)

while @xaño2>=@xaño
begin

	if not exists(select 1 from DocumentoCompraCabecera where estado='A'and YEAR(fec_emision)=convert(char(4),@xaño2)  group by YEAR(fec_emision))
	begin 
	insert into @tabla values(@xaño2,0.00)
	end
	else
	begin 
	insert into @tabla   select YEAR(fec_emision)as año, sum(importe)as importe from DocumentoCompraCabecera where estado='A'
	and YEAR(fec_emision)=convert(char(4),@xaño2)  group by YEAR(fec_emision)
	end
	------------------------------debajo ventas 
	if not exists(select 1 from DocumentoVentaCabecera where estado='A'and YEAR(fec_emision)=convert(char(4),@xaño2)  group by YEAR(fec_emision))
	begin 
	insert into @tabla2 values(@xaño2,0.00)
	end
	else
	begin 
	insert into @tabla2   select YEAR(fec_emision)as año, sum(importe)as importe from DocumentoVentaCabecera where estado='A'
	and YEAR(fec_emision)=convert(char(4),@xaño2)  group by YEAR(fec_emision)
	end

set	@xaño2=@xaño2-1
end

--select*from @tabla
declare @compras table
(
xañoCompras int,
importeCompras money,
totalcompras money
)
declare @total money
set @total=(select sum(importeCompras)from  @tabla)
insert into @compras select *,round((isnull(sum(importeCompras),0.00)/@total)*100,0)as totalcompras from @tabla group by xañoCompras, importeCompras order by xañoCompras desc

declare @ventas table
(
xañoVenta int,
importeVentas money,
totalventas money
)
declare @total2 money
set @total2=(select sum(importeVentas)from  @tabla2)
insert into @ventas select *,round((isnull(sum(importeVentas),0.00)/@total2)*100,0)as totalventas from @tabla2 group by xañoVentas, importeVentas order by xañoVentas desc


select c.xañoCompras as xaño,c.importeCompras,v.importeVentas  from @compras c
full join @ventas v
on c.xañoCompras=v.xañoVenta

GO

CREATE proc [dbo].[usp_Reporte_Anual_Ventas]
@xaño int,
@xaño2 int,
@cantidadAños int
as
/*declare @año int
declare @año2 int*/
set @xaño=@xaño-@cantidadAños
set @xaño2=@xaño2

declare @tabla table
(
año char(4),
importe money
)

while @xaño2>=@xaño
begin

	if not exists(select 1 from DocumentoVentaCabecera where estado='A'and YEAR(fec_emision)=convert(char(4),@xaño2)  group by YEAR(fec_emision))
	begin 
	insert into @tabla values(@xaño2,0.00)
	end
	else
	begin 
	insert into @tabla   select YEAR(fec_emision)as año, sum(importe)as importe from DocumentoVentaCabecera where estado='A'
	and YEAR(fec_emision)=convert(char(4),@xaño2)  group by YEAR(fec_emision)
	end

set	@xaño2=@xaño2-1
end

--select*from @tabla
declare @total money
set @total=(select sum(importe)from  @tabla)
select *,Round( (sum(importe)*100)/nullif(cast((select sum(importe) from @tabla)as float),0),2)as porcentaje  from @tabla group by año, importe order by año desc

GO

CREATE proc usp_Reporte_Compras_Por_Proveedor
@fechainicio char(8),
@fechafin char(8)
as
select dc.ruc,p.razonsocial, sum(dc.importe)as importe,
(select sum(importe) from DocumentoCompraCabecera where convert(char(8),fec_emision,112) between @fechainicio and @fechafin and estado='A') as xtotal,
ROUND((sum(dc.importe)*100)/nullif(cast((select sum(importe) from DocumentoCompraCabecera where convert(char(8),fec_emision,112) between @fechainicio and @fechafin and estado='A')as float),0),2) as porcentaje
from DocumentoCompraCabecera dc
inner join proveedores p
on dc.codproveedor=p.codproveedor
where dc.estado='A' and convert(char(8),dc.fec_emision,112) between @fechainicio and @fechafin
group by dc.ruc,p.razonsocial order by  importe desc

GO

CREATE proc usp_Reporte_Ingresos_Egresos_Graficos_Lineales
@año char(4) as
--VENTAS
declare @tabla1 table
(
año char(4),
mes varchar(2),
importe money
)
declare @mesMaximo1 int, @mes1 int
set @mesMaximo1= (select max(month(fec_emision))from DocumentoVentaCabecera where YEAR(fec_emision)=@año and estado='A')
set @mes1=1
while (@mes1<=@mesMaximo1)
begin
	
	if not exists(select 1 from DocumentoVentaCabecera where year(fec_emision)=@año and month(fec_emision)=@mes1 )
	begin
		insert into @tabla1 select @año,@mes1,0.00
	end
	else
	begin
		insert into @tabla1 select convert(char(4), year(fec_emision)),convert(varchar(2),month(fec_emision)),sum(importe) from DocumentoVentaCabecera
							where year(fec_emision)=@año and month(fec_emision)=@mes1 and estado='A'
							group by convert(char(4), year(fec_emision)),convert(varchar(2),month(fec_emision)) order by convert(varchar(2),month(fec_emision)) desc
	end

set @mes1=@mes1+1
end

--select *from @tabla1

--COMPRAS
declare @tabla table
(
año char(4),
mes varchar(2),
importe money
)
declare @mesMaximo int, @mes int
set @mesMaximo= (select max(month(fec_emision))from DocumentoCompraCabecera where YEAR(fec_emision)=@año and estado='A')
set @mes=1
while (@mes<=@mesMaximo)
begin
	
	if not exists(select 1 from documentocompracabecera where year(fec_emision)=@año and month(fec_emision)=@mes )
	begin
		insert into @tabla select @año,@mes,0.00
	end
	else
	begin
		insert into @tabla select convert(char(4), year(fec_emision)),convert(varchar(2),month(fec_emision)),sum(importe) from documentocompracabecera
							where year(fec_emision)=@año and month(fec_emision)=@mes and estado='A'
							group by convert(char(4), year(fec_emision)),convert(varchar(2),month(fec_emision)) order by convert(varchar(2),month(fec_emision)) desc
	end

set @mes=@mes+1
end

--select *from @tabla


declare @tabla2 table
(
añocompra char(4),
mescompra int,
importecompra money,
añoventa char(4),
mesventa int,
importeventa money
)

insert into @tabla2 select case when c.año is null then v.año else c.año end as añocompra, 
	   case when c.mes is null then v.mes else c.mes end as mescompra, 
	   case when c.importe is null then 0.00 else c.importe end as importecompra ,
	   case when v.año is null then c.año else v.año end as añoventa,
	   case when v.mes is null then c.mes else v.mes end as mesventa,
	   case when v.importe is null then 0.00 else v.importe end as importeventa from @tabla c
FULL JOIN @tabla1 v
on c.mes=v.mes

select añocompra, case when mescompra='1'then 'ENE'
					WHEN mescompra='2'then 'FEB'
					WHEN mescompra='3'then 'MAR'
					WHEN mescompra='4'then 'ABR'
					WHEN mescompra='5'then 'MAYO'
					WHEN mescompra='6'then 'JUN'
					WHEN mescompra='7'then 'JUL'
					WHEN mescompra='8'then 'AGO'
					WHEN mescompra='9'then 'SEP'
					WHEN mescompra='10'then 'OCT'
					WHEN mescompra='11'then 'NOV'
					WHEN mescompra='12'then 'DIC' END as xmes,
mescompra,importecompra,añoventa,mesventa,importeventa from @tabla2

GO

CREATE proc [dbo].[usp_Reporte_Mensual_Compras]
@año char(4)
as

/*declare @tabla table
(
año char(4),
xmes varchar(20),
importe money,
xtotal money
)
insert into @tabla*/ select convert(char(4),YEAR(fec_emision))as año, case when MONTH(fec_emision)='1'then 'ENERO'
		 when MONTH(fec_emision)='2'then 'FEBRERO'
		 when MONTH(fec_emision)='3'then 'MARZO'
		 when MONTH(fec_emision)='4'then 'ABRIL'
		 when MONTH(fec_emision)='5'then 'MAYO'
		 when MONTH(fec_emision)='6'then 'JUNIO'
		 when MONTH(fec_emision)='7'then 'JULIO'
		 when MONTH(fec_emision)='8'then 'AGOSTO'
		 when MONTH(fec_emision)='9'then 'SEPTIEMBRE'
		 when MONTH(fec_emision)='10'then 'OCTUBRE'
		 when MONTH(fec_emision)='11'then 'NOVIEMBRE'
		 when MONTH(fec_emision)='12'then 'DICIEMBRE'END AS xmes
		, sum(importe)as importe ,
		(select sum(importe) from DocumentoCompraCabecera where estado='A'and YEAR(fec_emision)=@año)as xtotal,/*
		round((isnull(sum(importe),0.00)/(select sum(importe) from DocumentoCompraCabecera where estado='A'and YEAR(fec_emision)=@año))*100,2)
		as porcentaje*/
		Round((sum(importe)*100)/nullif(cast((select sum(importe) from DocumentoCompraCabecera where estado='A'and YEAR(fec_emision)=@año)as float),0),2) as porcentaje
		 from DocumentoCompraCabecera where estado='A' and YEAR(fec_emision)=@año
group by MONTH(fec_emision),YEAR(fec_emision) order by YEAR(fec_emision)

GO

CREATE proc [dbo].[usp_Reporte_Mensual_Ventas]
@año char(4)
as

/*declare @tabla table
(
año char(4),
xmes varchar(20),
importe money,
xtotal money
)
insert into @tabla*/ select convert(char(4),YEAR(fec_emision))as año, case when MONTH(fec_emision)='1'then 'ENERO'
		 when MONTH(fec_emision)='2'then 'FEBRERO'
		 when MONTH(fec_emision)='3'then 'MARZO'
		 when MONTH(fec_emision)='4'then 'ABRIL'
		 when MONTH(fec_emision)='5'then 'MAYO'
		 when MONTH(fec_emision)='6'then 'JUNIO'
		 when MONTH(fec_emision)='7'then 'JULIO'
		 when MONTH(fec_emision)='8'then 'AGOSTO'
		 when MONTH(fec_emision)='9'then 'SEPTIEMBRE'
		 when MONTH(fec_emision)='10'then 'OCTUBRE'
		 when MONTH(fec_emision)='11'then 'NOVIEMBRE'
		 when MONTH(fec_emision)='12'then 'DICIEMBRE'END AS xmes
		, sum(importe)as importe ,
		(select sum(importe) from DocumentoVentaCabecera where estado='A'and YEAR(fec_emision)=@año)as xtotal,
		Round((sum(importe)*100)/nullif(cast((select sum(importe) from DocumentoVentaCabecera where estado='A'and YEAR(fec_emision)=@año)as float),0),2) as porcentaje
		 from DocumentoVentaCabecera where estado='A' and YEAR(fec_emision)=@año		
group by MONTH(fec_emision),YEAR(fec_emision) order by YEAR(fec_emision)

GO

CREATE proc usp_Reporte_min_max_lineal_por_mes
@año char(4)
as
declare @tabla table
(fecha varchar(2),
importe money
)
insert into @tabla
select month(dc.fec_emision) as fecha, sum(dc.importe)from documentocompracabecera dc 
where year(dc.fec_emision)=@año and dc.estado='A'group by month(dc.fec_emision)
union
select month(dv.fec_emision) as fecha, sum(dv.importe)from documentoventacabecera dv 
where year(dv.fec_emision)=@año and dv.estado='A'group by month(dv.fec_emision)
--select*from @tabla
select isnull( min(importe),0.00) as minimo,isnull(max(importe),0.00) as maximo from @tabla

GO

create proc [dbo].[usp_Reporte_producto_mas_vendido]
@fechainicio char(8),
@fechafin char(8)
as
select dd.codproducto, p.descripcionproductos,m.descripcionmarca,u.descripcionunidadmedida,p.unidadesXcodunidad, sum(dd.cantidad)as cantidad 
from documentoventadetalle dd
inner join documentoventacabecera dc
on dd.codocumento+dd.numero_serie+dd.numero_documento+dd.codlocal
=dc.codocumento+dc.numero_serie+dc.numero_documento+dc.codlocal
inner join productos p
on dd.codproducto+dd.codmarca+dd.codcategoria+dd.codunidad+dd.codlocal
=p.codproducto+p.codmarca+p.codcategoria+p.codunidad+p.codlocal
inner join marcas m
on dd.codmarca+dd.codlocal
=   m.codmarca+m.codlocal
inner join unidadmedida u
on dd.codunidad+dd.codlocal
=  u.codunidad+u.codlocal
where dc.estado='A' and convert(char(8),dd.fec_emision,112)between @fechainicio and @fechafin
group by dd.codproducto, p.descripcionproductos,m.descripcionmarca,u.descripcionunidadmedida,p.unidadesXcodunidad order by sum(dd.cantidad) desc

GO

create proc usp_ReporteCategorias_vendias_por_Fechas
--DocumentoCompraDetalle
@fechainicio char(8),
@fechafin char(8)
as
select c.descripcioncategoria, dd.codcategoria,sum(dd.preciocompra*dd.cantindad) as total
into #Temp
from DocumentoCompraCabecera dc
inner join DocumentoCompraDetalle dd
on dc.codocumento+dc.numero_serie+dc.numero_documento+dc.codlocal+dc.codproveedor
=dd.codocumento+dd.numero_serie+dd.numero_documento+dd.codlocal+dd.codproveedor
inner join categorias c
on dd.codcategoria=c.codcategoria
where dc.estado='A' and convert(char(8),dc.fec_emision,112) between @fechainicio and @fechafin
group by c.descripcioncategoria, dd.codcategoria order by sum(dd.preciocompra*dd.cantindad)desc

select p.*,round((isnull(sum(total),0.00)/  (select sum(total)from #Temp)  )*100,1)as porcentaje from #Temp p
group by p.descripcioncategoria,p.codcategoria,p.total order by total desc

GO

CREATE proc usp_Rpt_ingresos_En_Linea
@fechainicio char(8)
as
select dd.codproducto,p.descripcionproductos,m.descripcionmarca, u.descripcionunidadmedida,p.unidadesXcodunidad, Sum(dd.precioventa)*dd.cantidad as precioventa from DocumentoVentaDetalle dd
inner join DocumentoVentaCabecera dc
on dc.codocumento+dc.numero_serie+dc.numero_documento+dc.codlocal
= dd.codocumento+dd.numero_serie+dd.numero_documento+dd.codlocal
inner join productos p
on dd.codproducto=p.codproducto
inner join UnidadMedida u
on dd.codunidad=u.codunidad
inner join marcas m
on dd.codmarca=m.codmarca
where dc.estado='A' and convert(char(8), dd.fec_emision,112)=@fechainicio
group by dd.codproducto,p.descripcionproductos,m.descripcionmarca,u.descripcionunidadmedida,p.unidadesXcodunidad,dd.cantidad

GO

CREATE proc usp_sedes_combo
as
select '00'as codigo, 'SELECCIONAR SEDE'AS sede
union
select codigo, sede from sedes where estado='A'

GO

CREATE proc usp_selecciona_serieCorrelativo
@codocumento char(2),
@numero_serie char(3),
--@numero_documento char(8),
@codlocal char(2)
--@estado char(1)
as
declare @xnumero_correlativo char(8)

set @xnumero_correlativo =(select[numero_documento]from SerieCorrelativo where codocumento=@codocumento and numero_serie=@numero_serie 
and codlocal=@codlocal and estado='A')

select [codocumento], [numero_serie], [numero_documento], [codlocal], [estado], [codusuario], [fecreg], [fecmod] 
from SerieCorrelativo where codocumento=@codocumento and numero_serie=@numero_serie and codlocal=@codlocal and estado='A'
--store que llama a store para generar correlativo de documento
exec usp_genera_serieCorrelativo @codocumento,@numero_serie,@xnumero_correlativo,@codlocal

GO

CREATE proc usp_Serie_Por_Tipo_Documento
@codocumento char(2)
as

declare @fila int 

set @fila= (select count(numero_serie) from SerieCorrelativo where codocumento=@codocumento and estado='A')

if (@fila>=1)
begin
select numero_serie from SerieCorrelativo where codocumento=@codocumento and estado='A'
end
else
begin
select ''as numero_serie
end

GO

CREATE proc usp_SerieCorrelativo_actualizar
@codocumento char(2),
@numero_serie char(3),
@numero_seriex char(3),
@numero_documento char(8),
@codlocal char(2),
@estado char(1),
@codusuario char(8),
@fecreg datetime,
@fecmod datetime
 as

 if(@estado='A')
 begin
 update SerieCorrelativo set estado='I' where codocumento=@codocumento and numero_serie<>@numero_serie
 
update SerieCorrelativo set
numero_serie=ISNULL( @numero_serie,numero_serie),
numero_documento=isnull(@numero_documento,numero_documento),
estado = ISNULL(@estado , estado),
codusuario = ISNULL(@codusuario , codusuario),
fecreg = ISNULL(@fecreg , fecreg),
fecmod = ISNULL(@fecmod , fecmod)
where
codlocal = @codlocal and 
codocumento = @codocumento and 
--numero_documento = @numero_documento and 
numero_serie = @numero_seriex 
end
else
begin
update SerieCorrelativo set
numero_serie=ISNULL( @numero_serie,numero_serie),
numero_documento=isnull(@numero_documento,numero_documento),
estado = ISNULL(@estado , estado),
codusuario = ISNULL(@codusuario , codusuario),
fecreg = ISNULL(@fecreg , fecreg),
fecmod = ISNULL(@fecmod , fecmod)
where
codlocal = @codlocal and 
codocumento = @codocumento and 
--numero_documento = @numero_documento and 
numero_serie = @numero_seriex 
end

GO

CREATE proc usp_SerieCorrelativo_insertar
@codocumento char(2),
@numero_serie char(3),
@numero_documento char(8),
@codlocal char(2),
@estado char(1),
@codusuario char(8),
@fecreg datetime,
@fecmod datetime
 as

 if(@estado='A')
 begin

insert into SerieCorrelativo(codocumento ,numero_serie ,numero_documento ,codlocal ,estado ,codusuario ,fecreg ,fecmod )
 values
(@codocumento ,@numero_serie ,@numero_documento ,@codlocal ,@estado ,@codusuario ,@fecreg ,@fecmod )

update SerieCorrelativo set estado='I'where codocumento=@codocumento and numero_serie<>@numero_serie
end
else
begin

insert into SerieCorrelativo(codocumento ,numero_serie ,numero_documento ,codlocal ,estado ,codusuario ,fecreg ,fecmod )
 values
(@codocumento ,@numero_serie ,@numero_documento ,@codlocal ,@estado ,@codusuario ,@fecreg ,@fecmod )

end

GO

create proc usp_SerieCorrelativo_lista
as
select c.[codocumento],t.descripcionDocumento, c.[numero_serie], c.[numero_documento], 
 case when c.[estado]='A' then 'Activo' else 'Inactivo'end as estado, c.[codusuario],c.[codlocal], convert(char(10),c.[fecreg],103)as xfecreg,
convert(char(10),c.[fecmod],103)as xfecmod
from SerieCorrelativo c
inner join TipoDocumento t
on c.codocumento=t.codocumento
order by c.codocumento,c.fecreg

GO

CREATE proc usp_SerieCorrelativo_por_codigo
@codlocal char(2),
@codocumento char(2),
@numero_documento char(8),
@numero_serie char(3)


as
select [codocumento], [numero_serie], [numero_documento], [codlocal], [estado], [codusuario], 
convert(char(10),[fecreg],103) as xfecreg, convert(char(10),[fecmod],103)as xfecmod from SerieCorrelativo where codocumento=@codocumento
and numero_serie=@numero_serie --and numero_documento=@numero_documento
and codlocal= @codlocal

GO

create proc usp_SerieCorrelativo_por_Serie
@codocumento char(2),
@numero_serie char(3),
@codlocal char(2)
as
select [codocumento], [numero_serie], [numero_documento], [codlocal], [estado], [codusuario], [fecreg], [fecmod] 
from SerieCorrelativo where codocumento=@codocumento and numero_serie=@numero_serie and codlocal=@codlocal

GO

CREATE proc usp_tipoDocumento_combo
as
select'00'as codocumento,'SELECCIONAR' as descripciondocumento
union
select codocumento,UPPER(descripciondocumento) from TipoDocumento where estado='A'

GO

		CREATE proc [dbo].[usp_TipoDocumento_combo_activos]
			as
			select '00'as codocumento, 'SELECCIONAR'as descripcionDocumento
			union
			select codocumento, descripcionDocumento from TipoDocumento where estado='A'

GO

CREATE proc [dbo].[usp_TipoDocumento_editar]
@codocumento char(2), 
@descripcionDocumento varchar(50), 
@codlocal char(2), 
@estado char(1),
@igv money,
@codusuario varchar(20), 
--@fecreg datetime, 
@fecmod datetime
as
update TipoDocumento set descripcionDocumento= isnull(@descripcionDocumento,descripcionDocumento),
					codlocal=ISNULL(@codlocal, codlocal),
					estado=ISNULL(@estado, estado),
					igv=isnull(@igv, igv),
					codusuario=isnull(@codusuario,codusuario),
					--fecreg=isnull(@fecreg, fecreg),
					fecmod=isnull(@fecmod,fecmod)
			where codocumento=@codocumento

			select codocumento, descripcionDocumento, [codlocal], [estado],igv, [codusuario],
			convert(char(10),fechareg,103)as xfecreg,convert(char(10), [fecmod],103)as xfecmod
			from  TipoDocumento where codocumento=@codocumento

GO

create proc usp_TipoDocumento_igv
as
select [codocumento], [descripcionDocumento], [estado], [igv], [codlocal], [fechareg], [fecmod], [codusuario] from TipoDocumento where codocumento='01'

GO

CREATE proc [dbo].[usp_TipoDocumento_insertar]
@codocumento char(2),
@descripcionDocumento varchar(50),
@estado char(1),
@igv money,
@codlocal char(2),
@fechareg datetime,
@fecmod datetime,
@codusuario varchar(20)
as


insert into TipoDocumento values(@codocumento,@descripcionDocumento,@estado,@igv, @codlocal,@fechareg,@fecmod,@codusuario)

GO

CREATE proc [dbo].[usp_TipoDocumento_lista]
as
select codocumento, descripcionDocumento, case when estado='A' then 'Activo' else 'Inactivo'end as estado ,isnull(igv,'')as igv,
convert(char(10), fechareg,103)as xfecreg, convert(char(10), fecmod,103)as xfecmod , codusuario
from TipoDocumento order by codocumento

GO

		CREATE proc [dbo].[usp_TipoDocumento_lista_por_codigo]
			@codocumento char(2)
			as
			select codocumento, descripcionDocumento, [codlocal], [estado],igv, [codusuario], convert(char(10),fechareg,103)as xfecreg,convert(char(10), [fecmod],103)as xfecmod
			from TipoDocumento where codocumento=@codocumento

GO

CREATE proc usp_TipoPago_codigo
as
select  RIGHT(ltrim(rtrim(  isnull(('00'+ CONVERT(char(2), MAX(codtipopago+1))),'01'))),2)as codtipopago from TipoPago

GO

CREATE proc usp_tipopago_combo
as
select'00'as codtipopago,'SELECCIONAR' as descripciontipopago
union
select codtipopago,descripciontipopago  from tipopago where estado='A'

GO

create proc [dbo].[usp_TipoPago_editar]
@codtipopago char(2), 
@descripcionTipoPago varchar(50), 
@codlocal char(2), 
@estado char(1), 
@codusuario varchar(20), 
--@fecreg datetime, 
@fecmod datetime
as
update TipoPago set descripcionTipoPago= isnull(@descripcionTipoPago,descripcionTipoPago),
					codlocal=ISNULL(@codlocal, codlocal),
					estado=ISNULL(@estado, estado),
					codusuario=isnull(@codusuario,codusuario),
					--fecreg=isnull(@fecreg, fecreg),
					fecmod=isnull(@fecmod,fecmod)
			where codtipopago=@codtipopago

			

			select codtipopago, descripcionTipoPago, [codlocal], [estado], [codusuario],
			convert(char(10),[fecreg],103)as xfecreg,convert(char(10), [fecmod],103)as xfecmod
			from  TipoPago where codtipopago=@codtipopago

GO

	CREATE proc [dbo].[usp_TipoPago_insertar]
@descripcionTipoPago varchar(50),
@codlocal char(2),
@estado char(1),
@codusuario varchar(20),
@fecreg datetime,
@fecmod datetime 
as

declare @codtipopago char(5)
set @codtipopago=(select  isnull(('00'+ CONVERT(char(2), MAX(codtipopago+1))),'01') from TipoPago)
set @codtipopago= RIGHT(Ltrim(Rtrim(@codtipopago)),2)

insert into TipoPago (codtipopago,descripcionTipoPago,codlocal,estado,codusuario,fecreg,fecmod) 
		values(@codtipopago,@descripcionTipoPago,@codlocal,@estado,@codusuario,@fecreg,@fecmod)

GO

create proc [dbo].[usp_TipoPago_lista]
as
select codtipopago, descripcionTipoPago, case when estado='A' then 'Activo' else 'Inactivo'end as estado ,
convert(char(10), fecreg,103)as xfecreg, convert(char(10), fecmod,103)as xfecmod , codusuario
from TipoPago order by codtipopago

GO

	create proc [dbo].[usp_TipoPago_lista_por_codigo]
			@codtipopago char(2)
			as
			select codtipopago, descripcionTipoPago, [codlocal], [estado], [codusuario], convert(char(10),[fecreg],103)as xfecreg,convert(char(10), [fecmod],103)as xfecmod
			from TipoPago where codtipopago=@codtipopago

GO

create proc usp_tipopersona_combo
			as
			select '00'as codpersona, 'SELECCIONAR'AS descripcionpersona
			union
			select codpersona, descripcionpersona from tipopersona

GO

create proc [dbo].[usp_UnidadMedida_codigo]
as
select  RIGHT(ltrim(rtrim(  isnull(('00'+ CONVERT(char(2), MAX(codunidad+1))),'01'))),2)as codunidad from UnidadMedida

GO

CREATE proc usp_UnidadMedida_combo_activos
as
select'00'as codunidad,'SELECCIONAR' as descripcionunidadmedida
union
select codunidad,descripcionunidadmedida from UnidadMedida where estado='A'

GO

create proc [dbo].[usp_UnidadMedida_editar]
@codunidad char(3), 
@descripcionunidadmedida varchar(50), 
@codlocal char(2), 
@estado char(1), 
@codusuario varchar(20), 
--@fecreg datetime, 
@fecmod datetime
as
update UnidadMedida set descripcionunidadmedida= isnull(@descripcionunidadmedida,descripcionunidadmedida),
					codlocal=ISNULL(@codlocal, codlocal),
					estado=ISNULL(@estado, estado),
					codusuario=isnull(@codusuario,codusuario),
					--fecreg=isnull(@fecreg, fecreg),
					fecmod=isnull(@fecmod,fecmod)
			where codunidad=@codunidad

			select [codunidad], [descripcionunidadmedida], [codlocal], [estado], [codusuario],
			convert(char(10),[fecreg],103)as xfecreg,convert(char(10), [fecmod],103)as xfecmod
			from  UnidadMedida where codunidad=@codunidad

GO

	CREATE proc [dbo].[usp_UnidadMedida_insertar]
@descripcionunidadmedida varchar(50),
@codlocal char(2),
@estado char(1),
@codusuario varchar(20),
@fecreg datetime,
@fecmod datetime 
as

declare @codunidad char(5)
set @codunidad=(select  isnull(('00'+ CONVERT(char(2), MAX(codunidad+1))),'01') from UnidadMedida)
set @codunidad= RIGHT(Ltrim(Rtrim(@codunidad)),2)

insert into UnidadMedida values(@codunidad,@descripcionunidadmedida,@codlocal,@estado,@codusuario,@fecreg,@fecmod)

GO

create proc [dbo].[usp_UnidadMedida_lista]
as
select codunidad, descripcionunidadmedida, case when estado='A' then 'Activo' else 'Inactivo'end as estado ,
convert(char(10), fecreg,103)as xfecreg, convert(char(10), fecmod,103)as xfecmod , codusuario
from UnidadMedida order by codunidad

GO


	create proc [dbo].[usp_UnidadMedida_lista_por_codigo]
			@codunidad char(2)
			as
			select [codunidad], [descripcionunidadmedida], [codlocal], [estado], [codusuario], convert(char(10),[fecreg],103)as xfecreg,convert(char(10), [fecmod],103)as xfecmod
			from UnidadMedida where codunidad=@codunidad

GO

create proc usp_usuario_perfil_activos
@codperfil char(2),
@codlocal char(2)
as
select*from usuario_perfil where codperfil=@codperfil and codlocal=@codlocal
and estado='A'

GO


CREATE proc usp_usuario_perfil_editar
@codperfil char(2),
@codmenu char(3),
@estado char(1),
@codusuario varchar(20),
@codlocal char(2)
as
update usuario_perfil set estado=@estado, codusuario=@codusuario, codlocal=@codlocal
where codperfil=@codperfil and codmenu=@codmenu

GO

CREATE proc [dbo].[usp_usuario_perfil_generar]
@codperfil char(2),
@codusuario varchar(20),
@codlocal char(2)
as
insert into usuario_perfil select @codperfil,codmenu,'I',@codusuario,@codlocal from MENU

GO

CREATE proc usp_usuario_perfil_insertar
@codperfil char(2),
@codmenu char(3),
@estado char(1),
@codusuario varchar(20),
@codlocal char(2)
as

insert into usuario_perfil select @codperfil, codmenu,'I',@codusuario,'01' from MENU

GO

create proc usp_usuarios_editar
@codusuario varchar(20),
@codperfil char(2),
@codlocal char(2),
@apellidos varchar(100),
@nombres varchar(100),
@genero char(1),
@estado char(1),
@clave varchar(20),
@fereg datetime,
@fecmod datetime
 as
update usuarios set
codperfil = ISNULL(@codperfil , codperfil),
codlocal = ISNULL(@codlocal , codlocal),
apellidos = ISNULL(@apellidos , apellidos),
nombres = ISNULL(@nombres , nombres),
genero = ISNULL(@genero , genero),
estado = ISNULL(@estado , estado),
clave = ISNULL(@clave , clave),
fereg = ISNULL(@fereg , fereg),
fecmod = ISNULL(@fecmod , fecmod)
where
codusuario = @codusuario

GO

create proc usp_usuarios_insertar
@codusuario varchar(20),
@codperfil char(2),
@codlocal char(2),
@apellidos varchar(100),
@nombres varchar(100),
@genero char(1),
@estado char(1),
@clave varchar(20),
@fereg datetime,
@fecmod datetime
 as
insert into usuarios(codusuario ,codperfil ,codlocal ,apellidos ,nombres ,genero ,estado ,clave ,fereg ,fecmod )
 values
(@codusuario ,@codperfil ,@codlocal ,@apellidos ,@nombres ,@genero ,@estado ,@clave ,@fereg ,@fecmod )

GO

CREATE proc usp_usuarios_lista
as
select u.codusuario,u.apellidos,u.nombres,p.descripcionperfil, u.estado,u.genero,u.clave,u.codperfil, 
convert(char(10), u.fereg,103)as xfecreg,convert(char(10), u.fecmod,103)as xfecmod 
from usuarios u
inner join perfil p
on u.codperfil=p.codperfil

GO

CREATE proc [dbo].[usp_usuarios_login]
@codusuario varchar(20),
@codperfil char(2),
@codlocal char(2),
@clave varchar(20)
as
select u.[codusuario], u.[codperfil], u.[codlocal],u.[apellidos], u.[nombres], u.[genero], u.[estado], u.[clave],p.descripcionperfil, u.[fereg], u.[fecmod] 
from usuarios u 
inner join perfil p
on u.codperfil=p.codperfil
where u.codusuario=@codusuario and u.clave=@clave and u.codlocal=@codlocal and u.codperfil=@codperfil

GO

CREATE proc [dbo].[usp_ventas_dashboard]--'12'
@mes int
as
declare /*@mes int,*/ @incremento int, @totalanual money 
--set @mes= (select MONTH(getdate()))
set @incremento=1
--select @mes
set @totalanual=(select isnull(sum(importe),0.00)as importe  from DocumentoVentaCabecera where YEAR(fec_emision)=YEAR(getdate()))
create table #Ventas
(
mes int,
monto money,
porcentaje float
)

while @incremento<=@mes
begin
 --print @incremento
 insert into #Ventas select @incremento as mes, isnull(sum(importe),0.00)as importe,case when @totalanual=0.00 then 0.00 else round((isnull(sum(importe),0.00)/@totalanual)*100,1)end from DocumentoVentaCabecera where YEAR(fec_emision)=YEAR(getdate()) and MONTH(fec_emision)=@incremento
 set @incremento=@incremento+1
end
select mes,monto,porcentaje from #Ventas

GO

