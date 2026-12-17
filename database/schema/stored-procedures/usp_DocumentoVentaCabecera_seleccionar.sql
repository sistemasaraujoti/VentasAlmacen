CREATE proc [dbo].[usp_DocumentoVentaCabecera_seleccionar]
@codocumento char(2),
@numero_serie char(3),
@numero_documento char(8),
@codlocal char(2)
as
select u.nombres+' '+ u.apellidos as cajero, UPPER(c.razonsocial) as cliente,tp.descripcionTipoPago as descripcionTipoPago, dc.[codocumento],td.descripcionDocumento, dc.[numero_serie], dc.[numero_documento], dc.[codcliente], dc.[ruc], 
dc.[importe], dc.[subtotal], dc.[igv], dc.[igv_porcentaje], dc.[codtipopago], dc.[estado],convert(char(10), dc.[fec_emision],103)as xfec_emision, FORMAT(CONVERT(datetime, dc.fec_reg), 'hh:mm:ss tt')+' '+RIGHT(CONVERT(VARCHAR(50), dc.fec_reg, 109), 2) as HoraEmision, dc.[fec_reg], dc.[codlocal], dc.[codusuario] 
from DocumentoVentaCabecera dc 
inner join usuarios u
on dc.codusuario=u.codusuario
inner join clientes c
on dc.codcliente=c.cod_cliente
inner join TipoPago tp
on dc.codtipopago=tp.codtipopago
inner join TipoDocumento td
on dc.codocumento=td.codocumento
where dc.codocumento=@codocumento and dc.numero_serie=@numero_serie and dc.numero_documento=@numero_documento and dc.estado='A' and dc.codlocal=@codlocal

GO

