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

