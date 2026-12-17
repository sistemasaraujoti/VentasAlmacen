CREATE proc usp_tipopago_combo
as
select'00'as codtipopago,'SELECCIONAR' as descripciontipopago
union
select codtipopago,descripciontipopago  from tipopago where estado='A'

GO

