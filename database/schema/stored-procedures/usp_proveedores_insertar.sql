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

