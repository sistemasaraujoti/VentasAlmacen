create proc [dbo].[usp_almacen_codigo]
as
select  RIGHT(ltrim(rtrim(  isnull(('00'+ CONVERT(char(2), MAX(codalmacen+1))),'01'))),2)as codalmacen from almacen

GO

