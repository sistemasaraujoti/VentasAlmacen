create proc [dbo].[usp_UnidadMedida_codigo]
as
select  RIGHT(ltrim(rtrim(  isnull(('00'+ CONVERT(char(2), MAX(codunidad+1))),'01'))),2)as codunidad from UnidadMedida

GO

