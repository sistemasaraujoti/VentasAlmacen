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

