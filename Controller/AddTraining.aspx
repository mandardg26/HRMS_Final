<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="AddTraining.aspx.cs" Inherits="HRMS.Controller.AddTraining" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Add Training</title>
     <style>
        body {
            font-family: Arial, sans-serif;
            background: #f5f6f8;
            margin: 0;
            color: #172b4d;
        }

        .training-card {
            background: #fff;
            padding: 25px 30px;
            border: 1px solid #e5e7eb;
            border-radius: 6px;
            margin: 15px 20px;
        }

        .training-title {
            font-size: 24px;
            font-weight: 600;
            margin: 0 0 30px 0;
            color: #172b4d;
        }

        .training-field {
            margin-bottom: 2px;
        }

        .training-field label {
            display: block;
            color: #64748b;
            font-size: 16px;
            margin-bottom: 3px;
        }

        .training-control {
            display: block;
            width: 100%;
            height: 46px;
            padding: 8px 12px;
            border: 1px solid #dfe3e8;
            border-radius: 6px;
            font-size: 16px;
            color: #172b4d;
            background: #fff;
            box-sizing: border-box;
        }

        textarea.training-control {
            height: 76px;
            resize: vertical;
        }

        .training-actions {
            text-align: right;
            margin-top: 55px;
        }

        .btn-submit-training {
            background: #ff681f;
            color: #fff;
            border: none;
            border-radius: 6px;
            padding: 13px 22px;
            font-size: 16px;
            font-weight: 600;
            cursor: pointer;
        }

        .btn-submit-training:hover {
            background: #e95a16;
        }

        .message {
            display: block;
            margin-bottom: 12px;
        }
    </style>
   

</head>
<body>
    <form id="form1" runat="server">
         <div class="training-card">

            <h2 class="training-title">Add Training List</h2>

            <asp:Label ID="lblMessage" runat="server"
                CssClass="message" EnableViewState="false">
            </asp:Label>

            <div class="training-field">
                <label>Trainer</label>
                <asp:DropDownList ID="ddlTrainer" runat="server"
                    CssClass="training-control">
                </asp:DropDownList>
            </div>

            <div class="training-field">
                <label>Training Type</label>
                <asp:DropDownList ID="ddlTrainingType" runat="server"
                    CssClass="training-control">
                </asp:DropDownList>
            </div>

            <div class="training-field">
                <label>Employee</label>
                <asp:DropDownList ID="ddlEmployee" runat="server"
                    CssClass="training-control">
                </asp:DropDownList>
            </div>

            <div class="training-field">
                <label>Training Cost</label>
                <asp:TextBox ID="txtTrainingCost" runat="server"
                    CssClass="training-control"
                    TextMode="Number">
                </asp:TextBox>
            </div>

            <div class="training-field">
                <label>Description</label>
                <asp:TextBox ID="txtDescription" runat="server"
                    CssClass="training-control"
                    TextMode="MultiLine">
                </asp:TextBox>
            </div>

            <div class="training-field">
                <label>Status</label>
                <asp:DropDownList ID="ddlStatus" runat="server"
                    CssClass="training-control">
                    <asp:ListItem Text="Active" Value="Active" />
                    <asp:ListItem Text="Inactive" Value="Inactive" />
                </asp:DropDownList>
            </div>

            <div class="training-field">
                <label>Start Date</label>
                <asp:TextBox ID="txtStartDate" runat="server"
                    CssClass="training-control"
                    TextMode="Date">
                </asp:TextBox>
            </div>

            <div class="training-field">
                <label>End Date</label>
                <asp:TextBox ID="txtEndDate" runat="server"
                    CssClass="training-control"
                    TextMode="Date">
                </asp:TextBox>
            </div>

            <div class="training-actions">
                <asp:Button ID="btnSave" runat="server"
                    Text="Submit"
                    CssClass="btn-submit-training"
                    OnClick="btnSave_Click" />
            </div>

        </div>
    </form>
</body>
</html>
