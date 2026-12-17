CREATE proc usp_TipoPago_codigo
as
select  RIGHT(ltrim(rtrim(  isnull(('00'+ CONVERT(char(2), MAX(codtipopago+1))),'01'))),2)as codtipopago from TipoPago

GO

