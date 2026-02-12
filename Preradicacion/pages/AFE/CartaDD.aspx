<%@ Page Title="" Language="C#" MasterPageFile="~/master/MasterPage.master" AutoEventWireup="true" CodeFile="CartaDD.aspx.cs" Inherits="master_Default" %>

<%@ Register Src="../../controls/Message.ascx" TagName="Message" TagPrefix="uc1" %>
<%@ Register Src="../../controls/MessageAlert.ascx" TagName="MessageAlert" TagPrefix="uc2" %>

<%@ Register Src="../../controls/AFE/ctrTitle.ascx" TagName="ctrTitle" TagPrefix="uc3" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <!-- al final del body, ANTES de tu script que usa bootstrap -->
    <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/js/bootstrap.bundle.min.js"></script>

    <script type="text/javascript">
        // Marca todas las RadioButtonList dentro del panel indicado
        function marcarTodas(panelId, valor) {
            var container = $('#' + panelId);
            container.find('input[type=radio]').each(function () {
                var name = $(this).attr('name');
                // marcamos solo los que coincidan con el valor
                if ($(this).val() === valor) {
                    $(this).prop('checked', true);
                }
            });
        }
    </script>


    <!-- Encabezado 
    <div class="pt-1"></div>-->
    <div class="page-header">
        <uc3:ctrTitle ID="ctrTitle1" runat="server" />
        <%--<div class="callout callout-info">
            <h4 class="text-bold text-info">SISTEMA DIGITAL DE AFILIACIÓN Y NOVEDAD ELECTRÓNICA</h4>
            <p>Sistema que permite registrar tus solicitudes de afiliaciones de manera rápida y segura. </p>
        </div>--%><uc1:Message ID="Message1" runat="server" />
        <uc2:MessageAlert ID="MessageAlert1" runat="server" />
    </div>

    <div class="card card-primary">
        <div class="card-header">
            <h3 class="card-title text-bold">
               CARTA DE DERECHOS Y DEBERES Y CARTA DE DESEMPEÑO
            </h3>
        </div>
        <div class="card-body">
            <div class="row">
                <p>Deseamos asegurarnos de que estés al tanto de tus derechos y deberes. Por favor, completa esta encuesta; es un requisito indispensable para avanzar con el formulario de Afiliación.</p>
                <p>Consulte la carta de derechos y deberes y carta de desempeño en nuestro sitio web: <a href="https://www.nuevaeps.com.co/carta-derechos-deberes" class="text-bold" target="_blank">https://www.nuevaeps.com.co/carta-derechos-deberes</a></p>
            </div>
            <div class="row">
                <!-- Encuesta I -->
                <div class="col-md-6">
                    <div class="card card-primary" id="panel1">
                        <div class="card-header d-flex align-items-center">
                            <%--<strong>Encuesta I</strong>--%>
                            <div class="ml-auto btn-group btn-group-sm">
                                <%--<a onclick="marcarTodas('panel1','Si')">Todas SI</a>|
                                <a onclick="marcarTodas('panel1','No')">Todas NO</a>--%>
                                <button type="button" class="btn btn-sm btn-light" onclick="marcarTodas('panel1','Si')">Todas SI</button>
                                <button type="button" class="btn btn-sm btn-light" onclick="marcarTodas('panel1','No')">Todas NO</button>
                            </div>
                        </div>
                        <div class="card-body p-0">
                            <div class="table-responsive">
                                <table class="table table-bordered">
                                    <%--<thead class="thead-light">
                                    <tr>
                                        <th class="question">Pregunta</th>
                                        <th class="resp">Si / No</th>
                                    </tr>
                                </thead>--%>
                                    <tbody>
                                        <tr>
                                            <td class="question">1. ¿Recibió la carta de derechos y deberes del afiliado y del paciente antes del formulario?
                                            </td>
                                            <td class="resp">
                                                <asp:RadioButtonList ID="rbl1_1" runat="server" RepeatDirection="Horizontal" CssClass="form-inline">
                                                    <asp:ListItem Value="Si">Si</asp:ListItem>
                                                    <asp:ListItem Value="No">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="question">2. ¿Recibió la carta de desempeño con su puesto en el ranking?
                                            </td>
                                            <td class="resp">
                                                <asp:RadioButtonList ID="rbl1_2" runat="server" RepeatDirection="Horizontal" CssClass="form-inline">
                                                    <asp:ListItem Value="Si">Si</asp:ListItem>
                                                    <asp:ListItem Value="No">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="question">3. ¿Leyó el contenido de la carta de derechos y deberes del afiliado y del paciente?
                                            </td>
                                            <td class="resp">
                                                <asp:RadioButtonList ID="rbl1_3" runat="server" RepeatDirection="Horizontal" CssClass="form-inline">
                                                    <asp:ListItem Value="Si">Si</asp:ListItem>
                                                    <asp:ListItem Value="No">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="question">4. ¿Leyó el contenido de la carta de desempeño de la EPS?
                                            </td>
                                            <td class="resp">
                                                <asp:RadioButtonList ID="rbl1_4" runat="server" RepeatDirection="Horizontal" CssClass="form-inline">
                                                    <asp:ListItem Value="Si">Si</asp:ListItem>
                                                    <asp:ListItem Value="No">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="question">5. Si tuvo dudas, ¿fue asesorado adecuadamente por la EPS?
                                            </td>
                                            <td class="resp">
                                                <asp:RadioButtonList ID="rbl1_5" runat="server" RepeatDirection="Horizontal" CssClass="form-inline">
                                                    <asp:ListItem Value="Si">Si</asp:ListItem>
                                                    <asp:ListItem Value="No">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </td>
                                        </tr>
                                    </tbody>
                                </table>
                            </div>
                        </div>
                    </div>
                </div>

                <!-- Encuesta II -->
                <div class="col-md-6">
                    <div class="card card-primary" id="panel2">
                        <div class="card-header d-flex align-items-center">
                            <%--<strong>Encuesta II</strong>--%>
                            <div class="ml-auto btn-group btn-group-sm">
                                <%-- <a onclick="marcarTodas('panel2','Si')">Todas SI</a>|
                                <a onclick="marcarTodas('panel2','No')">Todas NO</a>--%>
                                <button type="button" class="btn btn-sm btn-light" onclick="marcarTodas('panel2','Si')">Todas SI</button>
                                <button type="button" class="btn btn-sm btn-light" onclick="marcarTodas('panel2','No')">Todas NO</button>
                            </div>
                        </div>
                        <div class="card-body p-0">
                            <div class="table-responsive">
                                <table class="table table-bordered">
                                    <%--<thead class="thead-light">
                                    <tr>
                                        <th class="question">Pregunta</th>
                                        <th class="resp">Si / No</th>
                                    </tr>
                                </thead>--%>
                                    <tbody>
                                        <tr>
                                            <td class="question">¿Así mismo autorizo a NUEVA EPS, para que envíe información vía teléfono y/o celular?</td>
                                            <td class="resp">
                                                <asp:RadioButtonList ID="rbl2_1" runat="server" RepeatDirection="Horizontal" CssClass="form-inline">
                                                    <asp:ListItem Value="Si">Si</asp:ListItem>
                                                    <asp:ListItem Value="No">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="question">¿Autorizo la entrega de la carta de derechos y deberes del afiliado y carta de desempeño en formato electrónico?
                                            </td>
                                            <td class="resp">
                                                <asp:RadioButtonList ID="rbl2_2" runat="server" RepeatDirection="Horizontal" CssClass="form-inline">
                                                    <asp:ListItem Value="Si">Si</asp:ListItem>
                                                    <asp:ListItem Value="No">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="question">¿Evitar impresiones para ser amigable con el planeta?
                                            </td>
                                            <td class="resp">
                                                <asp:RadioButtonList ID="rbl2_3" runat="server" RepeatDirection="Horizontal" CssClass="form-inline">
                                                    <asp:ListItem Value="Si">Si</asp:ListItem>
                                                    <asp:ListItem Value="No">No</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </td>
                                        </tr>

                                    </tbody>
                                </table>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
        <div class="card-footer text-right">            
            <asp:Button ID="btnInicio" runat="server" Text="Atras" CssClass="btn btn-dark" />
            <asp:Button ID="btnContinuar" runat="server" Text="Continuar" CssClass="btn btn-success" OnClick="btnContinuar_Click" />         
        </div>
    </div>
    
    <div class="modal fade" id="confirmModal" tabindex="-1" aria-labelledby="confirmModalLabel" aria-hidden="true">
        <div class="modal-dialog modal-dialog-centered">
            <div class="modal-content">
                <div class="modal-header bg-primary text-white">
                    <h5 class="modal-title" id="confirmModalLabel">Confirmación</h5>
                </div>
                <div class="modal-body">
                    <p id="confirmModalMessage" class="mb-0">¿Desea iniciar un nuevo proceso de afiliación?</p>
                </div>
                <div class="modal-footer">
                    <button id="modalAcceptBtn" type="button" class="btn btn-primary">Aceptar</button>
                    <button id="modalCancelBtn" type="button" class="btn btn-outline-secondary" data-bs-dismiss="modal">Cancelar</button>
                </div>
            </div>
        </div>
    </div>


    <script>
        // Guardamos instancia del modal bootstrap
        var confirmModalEl = document.getElementById('confirmModal');
        var confirmModal = new bootstrap.Modal(confirmModalEl);

        // URL destino a la que redirigir si el usuario acepta
        var __confirmTargetUrl = null;

        // Función que abre el modal (llamar en lugar de alert)
        // ejemplo: confirmNewProcess('/pages/IngresoAfiliacion.aspx');
        function confirmNewProcess(targetUrl, message) {
            __confirmTargetUrl = targetUrl || '/'; // url por defecto
            // si quieres mostrar un mensaje personalizado:
            if (message) {
                document.getElementById('confirmModalMessage').innerText = message;
            } else {
                document.getElementById('confirmModalMessage').innerText = '¿Desea iniciar un nuevo proceso de afiliación?';
            }

            confirmModal.show();
        }

        // Manejo del botón Aceptar (client-side redirect)
        document.getElementById('modalAcceptBtn').addEventListener('click', function (e) {
            // cerramos el modal visualmente
            confirmModal.hide();

            // Pequeña demora para que el modal se cierre visualmente antes de redirigir
            setTimeout(function () {
                if (__confirmTargetUrl) {
                    // redirigir
                    window.location.href = __confirmTargetUrl;
                }
            }, 200);
        });

    </script>
</asp:Content>

