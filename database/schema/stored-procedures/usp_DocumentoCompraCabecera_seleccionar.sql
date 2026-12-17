CREATE proc [dbo].[usp_DocumentoCompraCabecera_seleccionar]
@codocumento char(2),
@numero_serie char(3),
@numero_documento char(8),
@codlocal char(2),
@ruc char(11)
as
select u.nombres+' '+ u.apellidos as cajero,tp.descripcionTipoPago as descripcionTipoPago, dc.[codocumento],td.descripcionDocumento, dc.[numero_serie], dc.[numero_documento], dc.[ruc], 
dc.[importe], dc.[subtotal], dc.[igv], dc.[igv_porcentaje], dc.[codtipopago], dc.[estado],convert(char(10), dc.[fec_emision],103)as xfec_emision, dc.[HoraEmision], dc.[fec_reg], dc.[codlocal], dc.[codusuario] 
from DocumentoCompraCabecera dc 
inner join usuarios u
on dc.codusuario=u.codusuario
inner join TipoPago tp
on dc.codtipopago=tp.codtipopago
inner join TipoDocumento td
on dc.codocumento=td.codocumento
where dc.codocumento=@codocumento and dc.numero_serie=@numero_serie and dc.numero_documento=@numero_documento and dc.estado='A' and dc.codlocal=@codlocal
and dc.ruc=@ruc

GO

