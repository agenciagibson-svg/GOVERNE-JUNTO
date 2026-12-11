<%@ Page Title="" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true"
    CodeFile="Cadastrar.aspx.cs" Inherits="Cadastrar" %>

<%@ Register Src="Includes/CidadeUsuario.ascx" TagName="CidadeUsuarioUC" TagPrefix="uc1" %>
<asp:Content ID="HeaderContent" runat="server" ContentPlaceHolderID="HeaderContent">
    <script src='Scripts/Cadastrar.js?v=<asp:literal runat="server" ID="ltrCadastrarJs" />'
        type="text/javascript"></script>
</asp:Content>
<asp:Content ID="MainContent" ContentPlaceHolderID="MainContent" runat="Server">
    <div class="contentHeader wrapContent">
        <section class="content">
      <article>
        <header>
          <h1>Cadastrar</h1>
        </header>
        <p> Para encaminhar solicitações junto ao Poder Executivo de sua cidade é necessária a realização do seu cadastro, 
        para isso preencha os campos abaixo. Após o envio dos dados confirme o cadastro através do e-mail enviado para seu endereço eletrônico.</p>
        <fieldset class="simpleForm">
          <div class="boxRanking greyBox other">
            <h2> Outras formas de cadastro:</h2>
            <p>Caso você tenha cadastro em algum dos serviços abaixo, utilize-os para acesso ao site.</p>
            <ul class="openSocial">
              <li class="gplus"><a href="javascript:;">Google</a></li>
              <li class="facebook"><a href="javascript:;">Facebook</a></li>
            </ul>
          </div>
          <!--/.boxRanking-->
          
          <ul>
            <li style="width:59%;">
              <label>Nome (*):</label>
              <input id="txtNome" runat="server" class="txtField" type="text" maxlength="200" />
            </li>
            
            <li>
              <div class="formBox">
                  <label> E-mail (*):</label>
                  <input id="txtEmail" runat="server" class="txtField" type="text" maxlength="200" />
              </div>
              
              <div class="formBox">
                  <label> Repita seu E-mail (*):</label>
                  <input id="txtEmailConfirmacao" runat="server" class="txtField" type="text" maxlength="200" />
              </div>
            </li>
            
            <li>
              <div class="formBox">
                  <label>Estado(*):</label>
                  <asp:DropDownList CssClass="txtField" ID="ddlEstado" DataValueField="cdUF" DataTextField="dsUf" runat="server"></asp:DropDownList>
              </div>
              
              <div class="formBox">
                  <label>Cidade(*):</label>
                  <select class="txtField" ID="ddlCidade" runat="server">
                    <option value="">Selecione um estado primeiro</option>
                  </select>
              </div>
              
              <div class="formBox">
                  <label>Bairro(*):</label>
                  <select class="txtField" ID="ddlBairro" runat="server">
                    <option value="">Selecione uma cidades primeiro</option>
                  </select>
              </div>
            </li>
            
            <li style="width:59%;">
              <label>Senha (*):</label>
              <input id="txtSenha" class="txtField" type="password" maxlength="12" />
              <span class="infoPassword">
              <ol class="points">
                <li class="one">1</li>
                <li class="two">2</li>
                <li class="three">3</li>
                <li class="four">4</li>
              </ol>
              <span class="text" id="spanForcaSenha">&nbsp;</span> </span><span class="info">6 até
              12 caracteres.</span>
            </li>
            
            <li style="width:59%;">
              <label>Repita sua senha (*):</label>
              <input id="txtSenhaConfirmacao" class="txtField" type="password" maxlength="12" />
            </li>
            <li id="htmlLiSexo">
                <label>Sexo (*):</label>
                <label style="display:inline;"><input type="radio" name="sexo" id="radMasc" /><span style="position:relative;top:3px;">Masculino</span></label>
                <label style="display:inline;"><input type="radio" name="sexo" id="radFem" /><span style="position:relative;top:3px;">Feminino</span></label>
            </li>
            <li class="checkBox">
              <input type="checkbox" id="chkTermoAceiteLido" />
              <label>&nbsp;Eu li e aceito os <a  target="_blank" href="Termodeuso.aspx" id="lnkTermosUso">termos e regras de uso.</a></label>
            </li>
          </ul>
          <ul>
            <li>
              <button class="orange" id="btnCadastrar">Cadastrar</button>
            </li>
          </ul>
        </fieldset>
      </article>
    </section>
    </div>
</asp:Content>
