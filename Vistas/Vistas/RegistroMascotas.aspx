<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="RegistroMascotas.aspx.cs" Async="true" Inherits="Vistas.Vistas.RegistroMascotas" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>Registro Mascotas</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.0.2/dist/css/bootstrap.min.css" rel="stylesheet">
    <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.0.2/dist/js/bootstrap.bundle.min.js"></script>
    <script src="https://code.jquery.com/jquery-3.7.1.min.js"></script>
    <script src="../Scripts/Mascota/Mascota.js"></script>

    <style>
        .form-group {
            margin-bottom: 15px;
        }

        .form-label {
            margin-bottom: 5px;
        }

        .titulo {
            font-size: 36px;
            font-weight: bold;
            color: #333;
            text-align: center;
        }
    </style>
</head>
<body class="form-control bg-light d-flex justify-content-center align-items-center" style="height: 100vh;">
    <div>
        <asp:Label class="titulo" ID="lblEditar" runat="server">Registro de Mascotas</asp:Label>
        <form id="formulario_Mascota" class="form-check" runat="server">
            <fieldset>
                <legend>Datos Generales</legend>
                <div class="form-group">
                    <div class="form-label">Nombre:</div>
                    <asp:TextBox runat="server" ID="txtNombre" CssClass="form-control"></asp:TextBox>
                </div>
                <div class="form-group">
                    <div class="form-label">Raza:</div>
                    <asp:TextBox runat="server" ID="txtRaza" CssClass="form-control"></asp:TextBox>
                </div>
                <div class="form-group">
                    <div class="form-label">Curp:</div>
                    <asp:TextBox runat="server" ID="txtCURP" CssClass="form-control"></asp:TextBox>
                </div>
                <div class="form-group">
                    <div class="form-label">Sexo:</div>
                    <asp:DropDownList runat="server" ID="ddlSexo" CssClass="form-control"></asp:DropDownList>
                </div>
                <div class="form-group">
                    <div class="form-label">Dueño:</div>
                    <asp:DropDownList runat="server" ID="ddlDueño" CssClass="form-control"></asp:DropDownList>
                </div>
            </fieldset>
            <div class="form-group mt-4 text-center">
                <div class="btn-group">
                    <asp:Button ID="btnRegistrar" Text="Registrar" ClientIDMode="Static" CssClass="btn btn-dark btn-primary" runat="server" OnClick="btnRegistrar_Onclick" />
                    <asp:Button ID="btnActualizar" Text="Actualizar" Visible="False" ClientIDMode="Static" CssClass="btn btn-dark btn-primary" runat="server" OnClick="btnActualizar_OnClick" />
                    &nbsp;
                    <asp:Button ID="btnCancelar" Text="Cancelar" Visible="False" ClientIDMode="Static" CssClass="btn btn-danger" OnClick="btnCancelar_OnClick" runat="server" />
                    <asp:Literal ID="lblMensaje" runat="server"></asp:Literal>
                </div>
                <div class="form-group mt-4 text-center">
                    <button type="button" id="btnVisualizar" class="btn btn-secondary" data-bs-toggle="modal" data-bs-target="#modalMascotas">
                        Ver Mascotas
                    </button>
                </div>
            </div>

            <!-- Modal para Visualizar las Mascotas -->
            <div class="modal fade" id="modalMascotas" tabindex="-1" aria-labelledby="exampleModalLabel" aria-hidden="true">
                <div class="modal-dialog">
                    <div class="modal-content">
                        <div class="modal-header">
                            <asp:Label class="modal-title" ID="lblMascota" runat="server">Mascotas Registradas</asp:Label>
                            <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                        </div>
                        <div class="modal-body">
                            <asp:Repeater runat="server" ID="rptMascotasModal">

                                <ItemTemplate>
                                    <div class="card mb-3">
                                        <div class="card-body">
                                            <div class="btn-group float-end mb-3">
                                                <asp:Button ID="btnEditar" Text="Editar" ClientIDMode="Static" CssClass="btn btn-primary me-2" runat="server" data-bs-toggle="modal" data-bs-target="#modalMascotas" OnClick="btnEditar_OnClick" />
                                                <asp:Button ID="btnEliminar" Text="Eliminar" ClientIDMode="Static" CssClass="btn btn-danger" runat="server" OnClick="btnEliminar_OnClick" />
                                            </div>
                                            <div class="form-check">
                                                <asp:CheckBox runat="server" ID="chkMascota" OnCheckedChanged="chkMascota_CheckedChanged" data-mascotaid='<%# Eval("MascotaId") %>' />
                                            </div>
                                            <h5 class="card-title"><%# Eval("MascotaId") %></h5>
                                            <p class="card-text">Raza: <%# Eval("Nombre") %></p>
                                            <p class="card-text">Raza: <%# Eval("Raza") %></p>
                                            <p class="card-text">Edad: <%# Eval("Edad") %> años</p>
                                            <p class="card-text">Especie: <%# Eval("Especie") %></p>
                                            <p class="card-text">Dueño: <%# Eval("DueñoNombre") %></p>
                                        </div>
                                    </div>
                                </ItemTemplate>
                            </asp:Repeater>
                        </div>
                        <div class="modal-footer">
                            <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">Cerrar</button>
                        </div>
                    </div>
                </div>
            </div>
            <asp:HiddenField runat="server" ClientIDMode="Static" ID="selectItem" />

        </form>
    </div>
</body>
</html>

