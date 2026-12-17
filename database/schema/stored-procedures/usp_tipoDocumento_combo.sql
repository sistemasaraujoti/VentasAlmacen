CREATE proc usp_tipoDocumento_combo
as
select'00'as codocumento,'SELECCIONAR' as descripciondocumento
union
select codocumento,UPPER(descripciondocumento) from TipoDocumento where estado='A'

GO

