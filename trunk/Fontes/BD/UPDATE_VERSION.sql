# 03/11/2013
CREATE TABLE LocalizacaoUsuario_Tb (
	IdLocalizacaoUsuario int not null primary key identity(1,1),
	IdUsuario int not null,
	VrLatitude varchar(50) not null,
	VrLongitude varchar(50) not null,
	DtCriacao datetime not null,
	CONSTRAINT Fk_LocalizacaoUsuario_Usuario
		FOREIGN KEY (IdUsuario) REFERENCES Usuario_Tb (IdUsuario)
);

ALTER TABLE Usuario_Tb ADD
	DsHashMobile varchar(50) null,
	DtExpiracaoLoginMobile datetime;

# 08/11/2013
ALTER TABLE LocalizacaoUsuario_Tb ADD
	VrAccuracy decimal(8,0);

CREATE TABLE LocalizacaoTrecho_Tb (
	IdLocalizacaoTrecho int not null primary key identity(1,1),
	DtCriacao datetime not null default CURRENT_TIMESTAMP,
	IdUsuario int not null,
	CONSTRAINT FkLocalizacaoTrecho FOREIGN KEY(IdUsuario) REFERENCES Usuario_Tb (IdUsuario)
);

ALTER TABLE LocalizacaoUsuario_Tb ADD
	IdLocalizacaoTrecho int not null,
	constraint FkLocalizacaoPontoTrecho foreign key(IdLocalizacaoTrecho) references LocalizacaoTrecho_Tb(IdLocalizacaoTrecho);

-- 13/11/2013
CREATE TABLE TreinamentoConfiguracaoHorario_Tb (
	IdTreinamentoConfiguracaoHorario int not null primary key identity(1,1),
	DsHora varchar(6) not null,
	FlAtivo bit default 0
);

GO

INSERT INTO TreinamentoConfiguracaoHorario_Tb (DsHora) VALUES
('09:00', 0),
('10:00', 0),
('11:00', 0),
('13:00', 0),
('14:00', 1),
('15:00', 1),
('16:00', 1),
('17:00', 1);

GO

CREATE TABLE Treinamento_Tb (
	IdTreinamento int not null primary key identity(1,1),
	DtTreinamento datetime not null,
	IdTreinamentoConfiguracaoHorario int not null,
	IdUsuarioCriacao int not null,
	DtCriacao datetime not null,
	constraint fk_treinamento_usuario foreign key(IdUsuarioCriacao)
		references Usuario_Tb (IdUsuario),
	constraint fk_treinamento_horario foreign key(IdTreinamentoConfiguracaoHorario)
		references TreinamentoConfiguracaoHorario_Tb(IdTreinamentoConfiguracaoHorario)
);

GO

CREATE TABLE TreinamentoParticipante_Tb (
	IdTreinamentoParticipante int not null primary key identity(1,1),
	DsNome varchar(50) not null,
	DsEmail varchar(50) not null,
	IdTreinamento int not null,
	IdUsuarioCriacao int not null,
	DtCriacao datetime not null,
	constraint fk_participante_usuario foreign key(IdUsuarioCriacao)
		references Usuario_Tb(IdUsuario),
	constraint fk_participante_treinamento foreign key(IdTreinamento)
		references Treinamento_Tb (IdTreinamento)
);

GO

CREATE UNIQUE INDEX uix_dt_treinamento ON Treinamento_Tb (IdTreinamentoConfiguracaoHorario, DtTreinamento);

GO