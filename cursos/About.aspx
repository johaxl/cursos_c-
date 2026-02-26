<%@ Page Title="Cursos" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="About.aspx.cs" Inherits="cursos.About" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <br />
    <!-- Contenedor a pantalla completa con fondo degradado -->
    <div class="container-fluid bg-gradient text-light p-5 min-vh-100" style="background: linear-gradient(to bottom right, #343a40, #1e2125);">
        <h1 class="text-center mb-4">GESTIÓN DE CURSOS</h1>

        <div class="row">
            <!-- Formulario de nuevo curso -->
            <div class="col-md-5">
                <h3 class="text-info"><b>Nuevo Curso</b></h3>
                <hr class="border-info" />
                
                <div class="form-group">
                    <asp:Label ID="lbl_nombreCurso" runat="server" Text="Nombre del Curso:" CssClass="font-weight-bold"></asp:Label>
                    <asp:TextBox ID="txtNombre" CssClass="form-control bg-secondary text-white" runat="server"></asp:TextBox>
                </div>
                
                <div class="form-group mt-3">
                    <asp:Label ID="lbl_descripcionCurso" runat="server" Text="Descripción:" CssClass="font-weight-bold"></asp:Label>
                    <asp:TextBox ID="txtDescripcion" CssClass="form-control bg-secondary text-white" runat="server"></asp:TextBox>
                </div>

                <div class="mt-4">
                    <asp:Button ID="btnAgregarCurso" CssClass="btn btn-primary" runat="server" Text="Guardar" OnClick="btnAgregarCurso_Click" />
                    <asp:Button ID="btnCancelarCurso" CssClass="btn btn-outline-light ml-2" runat="server" Text="Cancelar" OnClick="btnCancelarCurso_Click" />
                </div>

                <div class="mt-4">
                    <asp:Label ID="lblMensajesCurso" runat="server" Text="" CssClass="alert d-block text-center"></asp:Label>
                </div>
            </div>

            <!-- Tabla de cursos -->
            <div class="col-md-7">
                <h3 class="text-info"><b>Listado de Cursos Registrados</b></h3>
                <hr class="border-info" />
                
                <asp:GridView ID="gvCursos" runat="server" AutoGenerateColumns="False" DataKeyNames="idCurso"
                    OnRowEditing="gvCursos_RowEditing"
                    OnRowUpdating="gvCursos_RowUpdating"
                    OnRowCancelingEdit="gvCursos_RowCancelingEdit"
                    OnRowDeleting="gvCursos_RowDeleting"
                    CssClass="table table-dark table-striped table-bordered table-hover text-center">
                    
                    <Columns>
                        <asp:BoundField DataField="idCurso" HeaderText="ID" ReadOnly="True" />
                        <asp:BoundField DataField="nomCurso" HeaderText="Nombre Curso" />
                        <asp:BoundField DataField="desCurso" HeaderText="Descripción Curso" />
                        <asp:CommandField ShowEditButton="True" ShowDeleteButton="True" />
                    </Columns>
                </asp:GridView>
            </div>
        </div>
    </div>
</asp:Content>
