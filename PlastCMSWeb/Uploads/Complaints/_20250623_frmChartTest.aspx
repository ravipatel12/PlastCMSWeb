<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/PlastERPReportMaster.master" AutoEventWireup="true" CodeFile="frmChartTest.aspx.cs" Inherits="UI_Masters_frmChartTest" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <div style="margin: 20px;">
        <div id="salaryChart" style="height: 450px;"></div>
    </div>


    <script src="../../DevExpress/jquery.min.js"></script>
    <%--<script src="../../Scripts/CommonFillDropdown.js?ver<%=DateTime.Now.Ticks.ToString()%>" type="text/javascript"></script>--%>
    <script src='<%= ResolveUrl("~/Scripts/select2.min.js") %>'></script>
    <link href="../../Styles/select2.min.css" rel="stylesheet" />
    <link href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/4.7.0/css/font-awesome.css" rel="stylesheet" />
    <link href="../../DevExpress/css/dx.common.css" rel="stylesheet" />
    <link href="../../DevExpress/css/dx.light.css" rel="stylesheet" />
    <script src="../../DevExpress/js/jszip.min.js"></script>
    <script src="../../DevExpress/js/exceljs.min.js"></script>
    <script src="../../DevExpress/js/FileSaver.min.js"></script>
    <script src="../../DevExpress/js/dx.all.js"></script>


    <script type="text/javascript">
        const employeeSalaries = [
            { Name: "Vishal Thayyil", Title: "Jr. Developer", Salary: 25000 },
            { Name: "Sajjan Goswami", Title: "Head of Department", Salary: 90000 },
            { Name: "Ravindra Sir", Title: "Sr. Developer", Salary: 75000 },
            { Name: "Piyush", Title: "Sr. Developer", Salary: 72000 },
            { Name: "Pankaj", Title: "Support", Salary: 30000 }
        ];

        $(function () {
            $("#salaryChart").dxChart({
                dataSource: employeeSalaries,
                commonSeriesSettings: {
                    argumentField: "Name",
                    type: "bar"
                },
                series: [
                    {
                        valueField: "Salary",
                        name: "Salary",
                        label: {
                            visible: true,
                            format: 'currency'
                        }
                    }
                ],
                title: {
                    text: "Employee Salary Chart"
                },
                tooltip: {
                    enabled: true,
                    customizeTooltip(arg) {
                        return {
                            text: `${arg.argumentText} (${arg.point.data.Title}): ₹${arg.valueText}`
                        };
                    }
                },
                argumentAxis: {
                    label: {
                        rotationAngle: -45
                    }
                },
                valueAxis: {
                    title: {
                        text: "Monthly Salary (₹)"
                    }
                },
                legend: {
                    visible: false
                }
            });
        });
    </script>

</asp:Content>

