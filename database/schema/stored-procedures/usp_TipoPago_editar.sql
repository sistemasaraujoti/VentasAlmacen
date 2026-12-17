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

