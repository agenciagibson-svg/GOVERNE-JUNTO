INSERT INTO Segmento_Tb (DsSegmento, DsIcone, FlTipoSegmento) VALUES
('Comissões', 'Images/icons_map/icon_map_cultura.png', 2), 
('Tramitação de Projetos', 'Images/icons_map/icon_map_cultura.png', 2);

-- 23 Plenário
-- 24 Comissões
-- 25 Tramitação de Projetos
INSERT INTO TipoSolicitacao_Tb (IdSegmento, DsTipoSolicitacao) VALUES
(23, 'Ordinária'), 
(23, 'Extraordinária'), 
(23, 'Especial'), 
(23, 'Solene'), 
(23, 'Preparatória');

INSERT INTO TipoSolicitacao_Tb (IdSegmento, DsTipoSolicitacao) VALUES
(24, 'Comissão Permanente'), 
(24, 'Comissão Especial'), 
(24, 'Comissão Parlamentar de Inquérito'), 
(24, 'Comissão Extraordinária'), 
(24, 'Comissão Interestadual Parlamentar'), 
(24, 'Ética');

INSERT INTO TipoSolicitacao_Tb (IdSegmento, DsTipoSolicitacao) VALUES
(25, 'Denúncia'),
(25, 'Indicação'),
(25, 'Mensagem'),
(25, 'Ofício da Procuradoria-Geral de Justiça'),
(25, 'Ofício de Comissão'),
(25, 'Ofício do Governador do Estado'),
(25, 'Ofício do Tribunal de Contas'),
(25, 'Ofício do Tribunal de Justiça'),
(25, 'Ofício do Tribunal Eleitoral'),
(25, 'Ofício do Vice-Governador do Estado'),
(25, 'Projeto de Lei'),
(25, 'Projeto de Lei Complementar'),
(25, 'Projeto de Lei Constitucional'),
(25, 'Projeto de Resolução'),
(25, 'Proposta de Ação Legislativa'),
(25, 'Proposta de Emenda à Constituição'),
(25, 'Recurso'),
(25, 'Representação'),
(25, 'Representação Popular'),
(25, 'Requerimento'),
(25, 'Requerimento de Anexação de Distrito'),
(25, 'Requerimento de Comissão'),
(25, 'Requerimento de Emancipação'),
(25, 'Requerimento sem Número'),
(25, 'Veto');