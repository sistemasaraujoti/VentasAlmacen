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

