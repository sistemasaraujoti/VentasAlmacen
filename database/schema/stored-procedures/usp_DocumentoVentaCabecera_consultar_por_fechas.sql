	CREATE proc [dbo].[usp_DocumentoVentaCabecera_consultar_por_fechas]
@fechainicio char(8),
@fechafin char(8)
as
select convert(char(10), dc.fec_emision,103)as sfec_emision , upper(td.descripcionDocumento)as descripcionDocumento,dc.numero_serie+' - '+dc.numero_documento+' - '+dc.codocumento+' - '+dc.codlocal as numero_documento,
c.razonsocial, u.nombres+' '+u.apellidos as usuario, tp.descripcionTipoPago,dc.importe,dc.subtotal,dc.igv, case when  dc.estado ='A' then 'CANCELADO' else 'ANULADO' END as estado,dc.codocumento
from DocumentoVentaCabecera dc
inner join TipoDocumento td
on dc.codocumento=td.codocumento
inner join clientes c
on dc.codcliente=c.cod_cliente
inner join TipoPago tp
on dc.codtipopago=tp.codtipopago 
inner join usuarios u
on u.codusuario=dc.codusuario
where CONVERT(char(8),dc.fec_emision,112)between @fechainicio and @fechafin
order by dc.fec_emision

GO

