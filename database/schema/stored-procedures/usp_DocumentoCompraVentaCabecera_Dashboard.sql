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

