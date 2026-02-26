<%@ Page Title="Módulos" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Modulos.aspx.cs" Inherits="cursos.Modulos" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <br />
    <!-- Contenedor a pantalla completa con fondo degradado -->
    <div class="container-fluid bg-gradient text-light p-5 min-vh-100" style="background: linear-gradient(to bottom right, #343a40, #1e2125);">
        <h1 class="text-center mb-4">GESTIÓN DE MÓDULOS</h1>

        <div class="row">
            <!-- Formulario para agregar o actualizar módulo -->
            <div class="col-md-5">
                <h3 class="text-info"><b>Nuevo Módulo</b></h3>
                <hr class="border-info" />
                
                <div class="form-group">
                    <asp:Label ID="lbl_idCurso" runat="server" Text="Curso:" CssClass="font-weight-bold"></asp:Label>
                    <asp:DropDownList ID="ddlCursos" CssClass="form-control bg-secondary text-white" runat="server"></asp:DropDownList>
                </div>
                
                <div class="form-group mt-3">
                    <asp:Label ID="lbl_nombreModulo" runat="server" Text="Nombre del Módulo:" CssClass="font-weight-bold"></asp:Label>
                    <asp:TextBox ID="txtNombreModulo" CssClass="form-control bg-secondary text-white" runat="server"></asp:TextBox>
                </div>
                
                <div class="form-group mt-3">
                    <asp:Label ID="lbl_duracionModulo" runat="server" Text="Duración (horas):" CssClass="font-weight-bold"></asp:Label>
                    <asp:TextBox ID="txtDuracionModulo" CssClass="form-control bg-secondary text-white" runat="server" />
                </div>

                <div class="mt-4">
                    <asp:Button ID="btnAgregarModulo" CssClass="btn btn-primary" runat="server" Text="Guardar" OnClick="btnAgregarModulo_Click" />
                    <asp:Button ID="btnCancelarModulo" CssClass="btn btn-outline-light ml-2" runat="server" Text="Cancelar" OnClick="btnCancelarModulo_Click" />
                </div>

                <div class="mt-4">
                    <asp:Label ID="lblMensajesModulo" runat="server" Text="" CssClass="alert d-block text-center"></asp:Label>
                </div>
            </div>

            <!-- Tabla de módulos -->
            <div class="col-md-7">
                <h3 class="text-info"><b>Listado de Módulos Registrados</b></h3>
                <hr class="border-info" />
                
                <asp:GridView ID="gvModulos" runat="server" AutoGenerateColumns="False" DataKeyNames="idModulo"
                    OnRowEditing="gvModulos_RowEditing"
                    OnRowUpdating="gvModulos_RowUpdating"
                    OnRowCancelingEdit="gvModulos_RowCancelingEdit"
                    OnRowDeleting="gvModulos_RowDeleting"
                    CssClass="table table-dark table-striped table-bordered table-hover text-center">
                    
                    <Columns>
                        <asp:BoundField DataField="idModulo" HeaderText="ID" ReadOnly="True" />
                        <asp:BoundField DataField="nomModulo" HeaderText="Nombre Módulo" />
                        <asp:BoundField DataField="durModulo" HeaderText="Duración (horas)" />
                        <asp:CommandField ShowEditButton="True" ShowDeleteButton="True" />
                    </Columns>
                </asp:GridView>
            </div>
        </div>
    </div>
</asp:Content>
