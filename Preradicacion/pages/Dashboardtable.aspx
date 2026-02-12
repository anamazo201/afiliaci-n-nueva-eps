<%@ Page Title="" Language="C#" MasterPageFile="~/master/MasterPageTable.master" AutoEventWireup="true" CodeFile="Dashboardtable.aspx.cs" Inherits="master_Default" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <section class="content-header">
      <div class="container-fluid">
        <div class="row mb-2">
          <div class="col-sm-6">
            <h1>Seguimiento Mesa de Control </h1>
          </div>
        </div>
      </div><!-- /.container-fluid -->
    </section>

    <div class="col-md-6">
        <p class="alert alert-default-info">
            <i class="fa fa-info-circle fa-lg" aria-hidden="true"></i><strong class="sr-only">Nota:</strong> Procesos Pendientes por Gestionar.
        </p>
    <div class="row">
        <div class="col-md-4">
            <!-- Info Boxes Style 2 -->
            <div class="info-box mb-3 bg-warning">
                <span class="info-box-icon"><i class="fas fa-tag"></i></span>

                <div class="info-box-content">
                    <span class="info-box-text">SAT</span>
                    <span class="info-box-number">200</span>
                </div>
                <!-- /.info-box-content -->
            </div>
        </div>
        <div class="col-md-4">
            <!-- /.info-box -->
            <div class="info-box mb-3 bg-success">
                <span class="info-box-icon"><i class="fas fa-calendar"></i></span>

                <div class="info-box-content">
                    <span class="info-box-text">AFILIACIÓN</span>
                    <span class="info-box-number">50</span>
                </div>
                <!-- /.info-box-content -->
            </div>
        </div>
        <div class="col-md-4">
            <!-- /.info-box -->
            <div class="info-box mb-3 bg-danger">
                <span class="info-box-icon"><i class="fas fa-cloud-upload-alt"></i></span>

                <div class="info-box-content">
                    <span class="info-box-text">INCLUSIÓN</span>
                    <span class="info-box-number">381</span>
                </div>
                <!-- /.info-box-content -->
            </div>
        </div>
    </div>
    <div class="row">
        <div class="col-md-4">
            <div class="info-box mb-3 bg-info">
                <span class="info-box-icon"><i class="fas fa-mobile-alt"></i></span>

                <div class="info-box-content">
                    <span class="info-box-text">MOVILIDAD</span>
                    <span class="info-box-number">921</span>
                </div>
                <!-- /.info-box-content -->
            </div>
        </div>
        <div class="col-md-4">
            <div class="info-box mb-3 bg-black">
                <span class="info-box-icon"><i class="fas fa-battery-full"></i></span>

                <div class="info-box-content">
                    <span class="info-box-text">REINGRESO</span>
                    <span class="info-box-number">21</span>
                </div>
                <!-- /.info-box-content -->
            </div>
        </div>
        <div class="col-md-4">
            <div class="info-box mb-3 bg-gradient-olive">
                <span class="info-box-icon"><i class="fas fa-circle-notch"></i></span>

                <div class="info-box-content">
                    <span class="info-box-text">RUAS</span>
                    <span class="info-box-number">121</span>
                </div>
                <!-- /.info-box-content -->
            </div>
        </div>
    </div>
    </div>
</asp:Content>

