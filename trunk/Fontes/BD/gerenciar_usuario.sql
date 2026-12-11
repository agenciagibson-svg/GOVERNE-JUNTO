--select * from Usuario_Tb

delete from SolicitacaoAnexo_Tb
where IdSolicitacaoInteracao in( select idsolicitacaointeracao from SolicitacaoInteracao_Tb where IdUsuarioInteracao not in(109,159,160,161,162,1283,1284,275,270,265,363))


delete from SolicitacaoInteracao_Tb
where IdUsuarioInteracao not in(109,159,160,161,162,1283,1284,275,270,265,363)

delete from  SolicitacaoLogIp_Tb
where IdUsuario not in(109,159,160,161,162,1283,1284,275,270,265,363)

delete from AreaInteresse_Tb
where idusuario not in(109,159,160,161,162,1283,1284,275,270,265,363)

delete from Solicitacao_Tb
where idusuariosolicitante not in(109,159,160,161,162,1283,1284,275,270,265,264,363)

delete from UsuarioPolitico_Tb
where idusuario not in(109,159,160,161,162,1283,1284,275,270,264,265,363)


delete from FacebookPost_Tb
where idusuario not in(109,159,160,161,162,1283,1284,275,270,264,265,363)


delete from usuario_tb
where idusuario not in(109,159,160,161,162,1283,1284,275,270,264,265,363)



