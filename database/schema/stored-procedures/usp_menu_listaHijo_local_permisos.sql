
create proc [dbo].[usp_menu_listaHijo_local_permisos]
@codlocal char(2)
as
select codmenu,nombremenu,nivel,isnull(url,'')as url, codlocal from menu 
where nivel='2' and codlocal=@codlocal order by codmenu

GO

