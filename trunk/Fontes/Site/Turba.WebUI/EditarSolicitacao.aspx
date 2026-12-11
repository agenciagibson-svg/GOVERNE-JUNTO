<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/Site.master" CodeFile="EditarSolicitacao.aspx.cs"
    Inherits="EditarSolicitacao" %>

<%@ Register Src="Includes/PainelLateral.ascx" TagName="PainelLateralUC" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeaderContent" runat="Server">
    <script type="text/javascript">
        var objSolicitacao = {
            "IdSolicitacao": null,
            "IdCidade": null,
            "IdBairro": null,
            "CdUF": null,
            "IdTipoSolicitacao": null,
            "IdUsuarioSolicitante": null,
            "IdStatusSolicitacao": null,
            "DsTituloSolicitacao": null,
            "CdCep": null,
            "DsLogradouro": null,
            "NrLogradouro": null,
            "DsComplemento": null,
            "DsUrlAmigavel": null,
            "DtCadastro": null,
            "VrLatitude": null,
            "VrLongitude": null,
            "QtApoioPositivo": null,
            "QtApoioNegativo": null,
            "DtUltimaInteracao": null,
            "FlSolicitacaoAprovada": null,
            "DsSolicitacao": null,
            "DtResolucao": null,
            "DsRespostaSolicitacao": null,
            "VrNota": null,
            "DsComentarioNota": null,
            "DsHashAvaliacaoUsuario": null,
            "DsHashRespostaPrefeitura": null,
            "FlReportada": null,
            "DtReportada": null,
            "DsMotivoCancelamento": null,
            "DtCancelamento": null,
            "IdUsuarioCancelamento": null,
            "QtLikes": null,
            "FlEnviadoPrefeitura": null,
            "FlEnviadoUsuario": null,
            "IdUsuarioPolitico": null,
            "FlApoioPolitico": null,
            "DtApoioPolitico": null,
            "FlEnviadoPolitico": null,
            "DsHashPolitico": null,
            "DsMotivoApoio": null,
            "FlPublicadoFacebook": null
        };
        $(document).ready(function () {
            $("#btnAtualizar").bind('click', function (event) {
                if (vcv("ddlEstado", "Estado") &&
                   vcv("ddlCidade", "Cidade") &&
                   vcv("ddlSegmento", "Segmento") &&
                   vcv("ddlTipoSolicitacao", "Tipo Solicitação") &&
                   vcv("ddlUsuarioSolicitante", "Usuário Solicitante") &&
                   vcv("ddlStatusSolicitacao", "Status da Solicitação") &&
                   vv("txtTituloSolicitacao", "Título da Solicitação") &&
                   vv("txtDataCadastro", "Data de Cadastro") &&
                   vv("txtLatitude", "Latitude") &&
                   vv("txtLongitude", "Longitude") &&
                   vv("txtQtdApoioPositivo", "Qtd. Apoio Positivo") &&
                   vv("txtQtdApoioNegativo", "Qtd.Apoio Negativo") &&
                   vv("txtDataUltimaInteracao", "Data de Última Interação") &&
                   vv("txtSolicitacao", "Corpo da Solicitação") &&
                   vv("txtQtdLikes", "Qtd. de Likes")) {

                    objSolicitacao.IdCidade = $("#ddlCidade option:selected").val();
                    objSolicitacao.IdBairro = $("#ddlBairro option:selected").val();
                    objSolicitacao.CdUF = $("#ddlEstado option:selected").val();
                    objSolicitacao.IdTipoSolicitacao = $("#ddlTipoSolicitacao option:selected").val();
                    objSolicitacao.IdUsuarioSolicitante = $("#ddlUsuarioSolicitante option:selected").val();
                    objSolicitacao.IdStatusSolicitacao = $("#ddlStatusSolicitacao option:selected").val();
                    objSolicitacao.DsTituloSolicitacao = $("#txtTituloSolicitacao").val();
                    objSolicitacao.CdCep = $("#txtCep").val();
                    objSolicitacao.DsLogradouro = $("#txtLogradouro").val();
                    objSolicitacao.NrLogradouro = $("#txtNrLogradouro").val();
                    objSolicitacao.DsComplemento = $("#txtComplemento").val();
                    objSolicitacao.DtCadastro = $("#txtDataCadastro").val();
                    objSolicitacao.VrLatitude = $("#txtLatitude").val();
                    objSolicitacao.VrLongitude = $("#txtLongitude").val();
                    objSolicitacao.QtApoioPositivo = $("#txtQtdApoioPositivo").val();
                    objSolicitacao.QtApoioNegativo = $("#txtQtdApoioNegativo").val();
                    objSolicitacao.DtUltimaInteracao = $("#txtDataUltimaInteracao").val();
                    objSolicitacao.FlSolicitacaoAprovada = $("#flSolicitacaoAprovada").is(":checked");
                    objSolicitacao.DsSolicitacao = $("#txtSolicitacao").val();
                    objSolicitacao.DtResolucao = $("#txtDataResolucao").val();
                    objSolicitacao.DsRespostaSolicitacao = $("#txtRespostaSolicitacao").val();
                    objSolicitacao.VrNota = $("#txtNotaAvaliacao").val();
                    objSolicitacao.DsComentarioNota = $("#txtComentarioNota").val();
                    objSolicitacao.DsHashAvaliacaoUsuario = $("#txtHashAvaliacaoUsuario").val();
                    objSolicitacao.DsHashRespostaPrefeitura = $("#txtHashRespostaPrefeitura").val();
                    objSolicitacao.FlReportada = $("#flReportada").is(":checked");
                    objSolicitacao.DtReportada = $("#txtDataReportada").val();
                    objSolicitacao.DsMotivoCancelamento = $("#txtMotivoCancelamento").val();
                    objSolicitacao.DtCancelamento = $("#txtDataCancelamento").val();
                    objSolicitacao.IdUsuarioCancelamento = $("#ddlUsuarioCancelamento option:selected").val();
                    objSolicitacao.QtLikes = $("#txtQtdLikes").val();
                    objSolicitacao.FlEnviadoPrefeitura = $("#flEnviadoPrefeitura").is(":checked");
                    objSolicitacao.FlEnviadoUsuario = $("#flEnviadoUsuario").is(":checked");
                    objSolicitacao.IdUsuarioPolitico = $("#ddlUsuarioPolitico option:selected").val();
                    objSolicitacao.FlApoioPolitico = $("#flApoioPolitico").is(":checked");
                    objSolicitacao.DtApoioPolitico = $("#txtDataApoioPolitico").val();
                    objSolicitacao.FlEnviadoPolitico = $("#flEnviadoPolitico").is(":checked");
                    objSolicitacao.DsHashPolitico = $("#txtHashApoioPolitico").val();
                    objSolicitacao.DsMotivoApoio = $("#txtJustificativaApoio").val();
                    objSolicitacao.FlPublicadoFacebook = $("#flPublicadoFacebook").is(":checked");
                    objSolicitacao.IdSolicitacao = solId;

                    for (i in objSolicitacao) {
                        if (objSolicitacao[i] === "")
                            objSolicitacao[i] = null;
                    }

                    ExecutaFuncao(PegarEnderecoPagina() + "/SalvarSolicitacao", { "solicitacao": objSolicitacao }, function (resposta) {
                        if (resposta == "") {
                            Turba.alerta("Solicitação alterada com sucesso!");
                            location.href = 'ListarSolicitacoesAdmin.aspx';
                        } else {
                            Turba.alerta(resposta);
                        }
                    });
                    return false;
                } else {
                    Turba.alerta("FALSE");
                    return false;
                }
            });
        });

        function vcv(id, nome) {
            if (typeof (id) == "string") {
                if ($("#" + id).size() == 0) {
                    console.warning(id + " não foi encontrado.");
                } else {
                    if ($("#" + id + " option:selected").val() == "") {
                        Turba.alerta("Por favor, preencha o campo " + nome + ".");
                        $("#" + id).focus();
                    } else {
                        return true;
                    }
                }
            } else {
                console.warning(id + " não é uma string.");
            }
            return false;
        }

        function vv(id, nome) {
            if (typeof (id) == "string") {
                if ($("#" + id).size() == 0) {
                    console.warning(id + " não foi encontrado.");
                } else {
                    if ($("#" + id).val() == "") {
                        Turba.alerta("Por favor, preencha o campo " + nome + ".");
                        $("#" + id).focus();
                        return false;
                    }
                }
            } else {
                console.warning(id + " não é uma string.");
            }
            return true;
        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <div class="contentHeader wrapContent">
        <section class="content hasColumn">
            <article>
                <header>
                    <h1>
                        Editar Solicitação</h1>
                </header>
                <fieldset class="simpleForm create criarSolicitacao criarDestaque">
                    <ul id="tbImagens">
                        <li class="halfMidle">
                            <label>
                                Estado:</label>
                            <select class="txtField" id="ddlEstado" runat="server">
                            </select>
                        </li>
                        <li class="halfMidle">
                            <label>
                                Cidade:</label>
                            <select class="txtField" id="ddlCidade" runat="server">
                            </select>
                        </li>
                        <li class="halfMidle">
                            <label>
                                Bairro:</label>
                            <select class="txtField" id="ddlBairro" runat="server">
                            </select>
                        </li>
                        <li class="halfMidle">
                            <label>
                                Segmento:</label>
                            <select class="txtField" id="ddlSegmento" runat="server">
                            </select>
                        </li>
                        <li class="halfMidle">
                            <label>
                                Tipo Solicitação:</label>
                            <select class="txtField" id="ddlTipoSolicitacao" runat="server">
                            </select>
                        </li>
                        <li class="halfMidle">
                            <label>
                                Solicitante:</label>
                            <select class="txtField" id="ddlUsuarioSolicitante" runat="server">
                            </select>
                        </li>
                        <li class="halfMidle">
                            <label>
                                Status da Solicitação:</label>
                            <select class="txtField" id="ddlStatusSolicitacao" runat="server">
                            </select>
                        </li>
                        <li class="halfMidle">
                            <label>
                                Título da Solicitação:</label>
                            <input type="text" class="txtField" id="txtTituloSolicitacao" runat="server" />
                        </li>
                        <li class="halfMidle">
                            <label>
                                CEP:</label>
                            <input type="text" class="txtField" id="txtCep" runat="server" />
                        </li>
                        <li class="halfMidle">
                            <label>
                                Logradouro:</label>
                            <input type="text" class="txtField" id="txtLogradouro" runat="server" />
                        </li>
                        <li class="halfMidle">
                            <label>
                                Nº Logradouro:</label>
                            <input type="text" class="txtField" id="txtNrLogradouro" runat="server" />
                        </li>
                        <li class="halfMidle">
                            <label>
                                Complemento:</label>
                            <input type="text" class="txtField" id="txtComplemento" runat="server" />
                        </li>
                        <li class="halfMidle">
                            <label>
                                URL Amigável:</label>
                            <input type="text" class="txtField" readonly="true" id="txtUrlAmigavel" runat="server" />
                        </li>
                        <li class="halfMidle">
                            <label>
                                Data de Cadastro:</label>
                            <input type="text" class="txtField" id="txtDataCadastro" runat="server" />
                        </li>
                        <li class="halfMidle">
                            <label>
                                Latitude:</label>
                            <input type="text" class="txtField" id="txtLatitude" runat="server" />
                        </li>
                        <li class="halfMidle">
                            <label>
                                Longitude:</label>
                            <input type="text" class="txtField" id="txtLongitude" runat="server" />
                        </li>
                        <li class="halfMidle">
                            <label>
                                Qtd. Apoio Positivo:</label>
                            <input type="text" class="txtField" id="txtQtdApoioPositivo" runat="server" />
                        </li>
                        <li class="halfMidle">
                            <label>
                                Qtd. Apoio Negativo:</label>
                            <input type="text" class="txtField" id="txtQtdApoioNegativo" runat="server" />
                        </li>
                        <li class="halfMidle">
                            <label>
                                Data da Última Interação:</label>
                            <input type="text" class="txtField" id="txtDataUltimaInteracao" runat="server" />
                        </li>
                        <li class="halfMidle">
                            <label>
                                Solicitação Aprovada?:</label>
                            <input type="checkbox" id="flSolicitacaoAprovada" runat="server" />
                            Marque para sim, desmarque para não </li>
                        <li class="halfMidle">
                            <label>
                                Corpo da Solicitação:</label>
                            <textarea class="txtField" id="txtSolicitacao" runat="server"></textarea>
                        </li>
                        <li class="halfMidle">
                            <label>
                                Data de Resolução:</label>
                            <input type="text" class="txtField" id="txtDataResolucao" runat="server" />
                        </li>
                        <li class="halfMidle">
                            <label>
                                Resposta da Solicitação:</label>
                            <textarea class="txtField" id="txtRespostaSolicitacao" runat="server"></textarea>
                        </li>
                        <li class="halfMidle">
                            <label>
                                Nota Avaliação:</label>
                            <input type="text" class="txtField" id="txtNotaAvaliacao" runat="server" />
                        </li>
                        <li class="halfMidle">
                            <label>
                                Comentário da Nota:</label>
                            <textarea class="txtField" id="txtComentarioNota" runat="server"></textarea>
                        </li>
                        <li class="halfMidle">
                            <label>
                                Hash Avaliação Usuário:</label>
                            <input type="text" class="txtField" id="txtHashAvaliacaoUsuario" runat="server" readonly="true" />
                        </li>
                        <li class="halfMidle">
                            <label>
                                Hash Resposta Prefeitura:</label>
                            <input type="text" class="txtField" id="txtHashRespostaPrefeitura" runat="server"
                                readonly="true" />
                        </li>
                        <li class="halfMidle">
                            <label>
                                Reportada?:</label>
                            <input type="checkbox" id="flReportada" runat="server" />
                            Marque para sim, desmarque para não </li>
                        <li class="halfMidle">
                            <label>
                                Data em que foi reportada:</label>
                            <input type="text" class="txtField" id="txtDataReportada" runat="server" />
                        </li>
                        <li class="halfMidle">
                            <label>
                                Motivo do Cancelamento:</label>
                            <input type="text" class="txtField" id="txtMotivoCancelamento" runat="server" />
                        </li>
                        <li class="halfMidle">
                            <label>
                                Data de Cancelamento:</label>
                            <input type="text" class="txtField" id="txtDataCancelamento" runat="server" />
                        </li>
                        <li class="halfMidle">
                            <label>
                                Usuário Cancelamento:</label>
                            <select class="txtField" id="ddlUsuarioCancelamento" runat="server">
                            </select>
                        </li>
                        <li class="halfMidle">
                            <label>
                                Qtd Likes:</label>
                            <input type="text" class="txtField" id="txtQtdLikes" runat="server" />
                        </li>
                        <li class="halfMidle">
                            <label>
                                Enviado para a prefeitura?:</label>
                            <input type="checkbox" id="flEnviadoPrefeitura" runat="server" />
                            Marque para sim, desmarque para não </li>
                        <li class="halfMidle">
                            <label>
                                Enviada para o usuário?:</label>
                            <input type="checkbox" id="flEnviadoUsuario" runat="server" />
                            Marque para sim, desmarque para não </li>
                        <li class="halfMidle">
                            <label>
                                Político associado:</label>
                            <select class="txtField" id="ddlUsuarioPolitico" runat="server">
                            </select>
                        </li>
                        <li class="halfMidle">
                            <label>
                                Apoio Político?:</label>
                            <input type="checkbox" id="flApoioPolitico" runat="server" />
                            Marque para sim, desmarque para não </li>
                        <li class="halfMidle">
                            <label>
                                Data de Apoio Político:</label>
                            <input type="text" class="txtField" id="txtDataApoioPolitico" runat="server" />
                        </li>
                        <li class="halfMidle">
                            <label>
                                Enviado ao Político?:</label>
                            <input type="checkbox" id="flEnviadoPolitico" runat="server" />
                            Marque para sim, desmarque para não </li>
                        <li class="halfMidle">
                            <label>
                                Hash Apoio Político:</label>
                            <input type="text" class="txtField" id="txtHashApoioPolitico" runat="server" readonly="true" />
                        </li>
                        <li class="halfMidle">
                            <label>
                                Justificativa Apoio:</label>
                            <textarea class="txtField" id="txtJustificativaApoio" runat="server"></textarea>
                        </li>
                        <li class="halfMidle">
                            <label>
                                Publicado no facebook?:</label>
                            <input type="checkbox" id="flPublicadoFacebook" runat="server" />
                            Marque para sim, desmarque para não </li>
                        <li class="halfMidle">
                            <button type="submit" class="orange" id="btnAtualizar">
                                Atualizar</button>
                        </li>
                    </ul>
                </fieldset>
            </article>
        </section>
        <uc1:PainelLateralUC ID="PainelLateralUC1" runat="server" />
    </div>
</asp:Content>
