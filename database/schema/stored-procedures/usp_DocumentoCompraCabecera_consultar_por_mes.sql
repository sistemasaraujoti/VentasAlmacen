CREATE proc [dbo].[usp_DocumentoCompraCabecera_consultar_por_mes]
@año char(4),
@xmes char(2)
as
select convert(char(10), dc.fec_emision,103)as sfec_emision , upper(td.descripcionDocumento)as descripcionDocumento,dc.numero_serie+' - '+dc.numero_documento+' - '+dc.codocumento as numero_documento,
p.razonsocial,p.ruc,tp.descripcionTipoPago,dc.importe,dc.subtotal,dc.igv, case when  dc.estado ='A' then 'CANCELADO' else 'ANULADO' END as estado,dc.codocumento
from DocumentoCompraCabecera dc
inner join TipoDocumento td
on dc.codocumento=td.codocumento
inner join proveedores p
on dc.codproveedor=p.codproveedor
inner join TipoPago tp
on dc.codtipopago=tp.codtipopago 
inner join tipopersona tpe
on p.codpersona=tpe.codpersona
where YEAR(dc.fec_emision)=@año and MONTH(dc.fec_emision)=@xmes
order by dc.fec_emision

GO

