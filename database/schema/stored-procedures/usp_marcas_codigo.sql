create proc [dbo].[usp_marcas_codigo]
as
select  RIGHT(ltrim(rtrim(  isnull(('0000'+ CONVERT(char(4), MAX(codmarca+1))),'0001'))),4)as codmarca from marcas

GO

