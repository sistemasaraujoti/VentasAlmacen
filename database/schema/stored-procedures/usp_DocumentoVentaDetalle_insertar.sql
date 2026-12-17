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

