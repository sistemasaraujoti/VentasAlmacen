create proc usp_TipoDocumento_igv
as
select [codocumento], [descripcionDocumento], [estado], [igv], [codlocal], [fechareg], [fecmod], [codusuario] from TipoDocumento where codocumento='01'

GO

