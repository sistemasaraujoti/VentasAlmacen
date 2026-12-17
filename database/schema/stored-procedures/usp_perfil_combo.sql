CREATE proc [dbo].[usp_perfil_combo]
as
select '00'as codperfil, 'SELECCIONAR'AS descripcionperfil
union
select codperfil, descripcionperfil from perfil where estado='A'

GO

