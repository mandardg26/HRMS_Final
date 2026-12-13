	<%@ Page Title="" Language="C#" MasterPageFile="~/Controller/UserWeb.Master" AutoEventWireup="true" CodeBehind="UserMaster.aspx.cs" Inherits="HRMS.WebForm2" %>

	<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
	</asp:Content>
	<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

			<!-- Page Wrapper -->
	<div class="page-wrapper">
		<div class="content">

		<div class="d-md-flex d-block align-items-center justify-content-between page-breadcrumb mb-3">
				<div class="my-auto mb-2">
					<h2 class="mb-1">Employee Dashboard</h2>
					<nav>
						<ol class="breadcrumb mb-0">
							<li class="breadcrumb-item">
								<a href="UserMaster.aspx"><i class="ti ti-smart-home"></i></a>
							</li>
							<li class="breadcrumb-item">
								Dashboard
							</li>
							<li class="breadcrumb-item active" aria-current="page">Employee Dashboard</li>
						</ol>
					</nav>
				</div>
				<div class="d-flex my-xl-auto right-content align-items-center flex-wrap ">
					<%--<div class="me-2 mb-2">
						<div class="dropdown">
							<a href="javascript:void(0);" class="dropdown-toggle btn btn-white d-inline-flex align-items-center" data-bs-toggle="dropdown">
								<i class="ti ti-file-export me-1"></i>Export
							</a>
							<ul class="dropdown-menu  dropdown-menu-end p-3">
								<li>
									<a href="javascript:void(0);" class="dropdown-item rounded-1"><i
										class="ti ti-file-type-pdf me-1"></i>Export as PDF</a>
								</li>
								<li>
									<a href="javascript:void(0);" class="dropdown-item rounded-1"><i
										class="ti ti-file-type-xls me-1"></i>Export as Excel </a>
								</li>
							</ul>
						</div>
					</div>
					<div class="input-icon w-120 position-relative mb-2">
						<span class="input-icon-addon">
							<i class="ti ti-calendar text-gray-9"></i>
						</span>
						<input type="text" class="form-control datetimepicker" value="15 Apr 2025">
					</div>--%>
					<div class="ms-2 head-icons">
						<a href="javascript:void(0);" class="" data-bs-toggle="tooltip" data-bs-placement="top" data-bs-original-title="Collapse" id="collapse-header">
							<i class="ti ti-chevrons-up"></i>
						</a>
					</div>
				</div>
			</div>
			<!-- /Breadcrumb -->

		<asp:Label ID="lblMessage" runat="server" Visible="false"></asp:Label>
		<asp:Panel ID="pnlBanner" runat="server" CssClass="alert bg-secondary-transparent alert-dismissible fade show mb-4">
			<asp:Label ID="lblBanner" runat="server"></asp:Label>
			<button type="button" class="btn-close fs-14" data-bs-dismiss="alert" aria-label="Close"><i class="ti ti-x"></i></button>
		</asp:Panel>
			<div class="row">
				<div class="col-xl-4 d-flex">
					<div class="card position-relative flex-fill">
						<div class="card-header bg-dark">
							<div class="d-flex align-items-center">
								<span class="avatar avatar-lg avatar-rounded border border-white border-2 flex-shrink-0 me-2">
									<img id="imgProfile" runat="server" alt="Img" />
								</span>
								<div>
									<h5 class="text-white mb-1">
										<asp:Label ID="lblName" runat="server"></asp:Label></h5>
									<div class="d-flex align-items-center">
										<p class="text-white fs-12 mb-0">
											<asp:Label ID="lblDesignation" runat="server"></asp:Label></p>
										<span class="mx-1"><i class="ti ti-point-filled text-primary"></i></span>
										<p class="fs-12">
											<asp:Label ID="lblDepartment" runat="server"></asp:Label></p>
									</div>
								</div>
							</div>
						</div>
						<div class="card-body">
							<div class="mb-3">
								<span class="d-block mb-1 fs-13">Phone Number</span>
								<p class="text-gray-9">
									<asp:Label ID="lblPhone" runat="server"></asp:Label></p>
							</div>
							<div class="mb-3">
								<span class="d-block mb-1 fs-13">Email Address</span>
								<p class="text-gray-9">
									<asp:Label ID="lblEmail" runat="server"></asp:Label></p>
							</div>
							<div class="mb-3">
								<span class="d-block mb-1 fs-13">Reporting Manager</span>
								<p class="text-gray-9">
									<asp:Label ID="lblManager" runat="server"></asp:Label></p>
							</div>
							<div>
								<span class="d-block mb-1 fs-13">Joined on</span>
								<p class="text-gray-9">
									<asp:Label ID="lblJoined" runat="server"></asp:Label></p>
							</div>
						</div>
					</div>
				</div>
				<div class="col-xl-5 d-flex">
					<div class="card flex-fill">
						<div class="card-header">
							<div class="d-flex align-items-center justify-content-between flex-wrap row-gap-2">
								<h5>Leave Details</h5>
								<div class="dropdown">
									<a href="javascript:void(0);" class="btn btn-white border btn-sm d-inline-flex align-items-center" data-bs-toggle="dropdown">
										<i class="ti ti-calendar me-1"></i>2024
									</a>
									<ul class="dropdown-menu  dropdown-menu-end p-3">
										<li>
											<a href="javascript:void(0);" class="dropdown-item rounded-1">2024</a>
										</li>
										<li>
											<a href="javascript:void(0);" class="dropdown-item rounded-1">2023</a>
										</li>
										<li>
											<a href="javascript:void(0);" class="dropdown-item rounded-1">2022</a>
										</li>
									</ul>
								</div>
							</div>
						</div>
						<div class="card-body">
							<div class="row align-items-center">
								<div class="col-md-6">
									<div class="mb-3">
										<div class="mb-3">
											<p class="d-flex align-items-center"><i class="ti ti-circle-filled fs-8 text-dark me-1"></i>
												<span class="text-gray-9 fw-semibold me-1"><asp:Label ID="lblOnTime" runat="server"></asp:Label></span>
												on time
											</p>
										</div>
										<div class="mb-3">
											<p class="d-flex align-items-center"><i class="ti ti-circle-filled fs-8 text-success me-1"></i>
												<span class="text-gray-9 fw-semibold me-1">
													<asp:Label ID="lblLate" runat="server"></asp:Label></span>

												Late Attendance
											</p>
										</div>
										<%--<div class="mb-3">
											<p class="d-flex align-items-center">
												<i class="ti ti-circle-filled fs-8 text-primary me-1"></i>
												<span class="text-gray-9 fw-semibold me-1">658</span>
												Work From Home
											</p>
										</div>--%>
										<div class="mb-3">
											<p class="d-flex align-items-center"><i class="ti ti-circle-filled fs-8 text-danger me-1"></i>
												<span class="text-gray-9 fw-semibold me-1">
													<asp:Label ID="lblAbsent" runat="server"></asp:Label></span>

												Absent
											</p>
										</div>
										<%--<div>
											<p class="d-flex align-items-center"><i class="ti ti-circle-filled fs-8 text-warning me-1"></i>
												<span class="text-gray-9 fw-semibold me-1">68</span>
												Sick Leave
											</p>
										</div>--%>
									</div>
								</div>
								<div class="col-md-6">
									<div class="mb-3 d-flex justify-content-md-end">
										<div id="leaves-donut"></div>
									</div>
								</div>
								<%--<div class="col-md-12">
									<div class="form-check mt-2">
										<input class="form-check-input" type="checkbox" id="todo1">
										<label class="form-check-label" for="todo1">Better than  <span class="text-gray-9">85%</span> of Employees</label>
									</div>
								</div>--%>
							</div>
						</div>
					</div>
				</div>
				<div class="col-xl-3 d-flex">
					<div class="card flex-fill">
						<div class="card-header">
							<div class="d-flex align-items-center justify-content-between flex-wrap row-gap-2">
								<h5>Leave Details</h5>
								<div class="dropdown">
									<a href="javascript:void(0);" class="btn btn-white border btn-sm d-inline-flex align-items-center" data-bs-toggle="dropdown">
										<i class="ti ti-calendar me-1"></i>2024
									</a>
									<ul class="dropdown-menu  dropdown-menu-end p-3">
										<li>
											<a href="javascript:void(0);" class="dropdown-item rounded-1">2024</a>
										</li>
										<li>
											<a href="javascript:void(0);" class="dropdown-item rounded-1">2023</a>
										</li>
										<li>
											<a href="javascript:void(0);" class="dropdown-item rounded-1">2022</a>
										</li>
									</ul>
								</div>
							</div>
						</div>
						<div class="card-body">
							<div class="row align-items-center">
								<div class="col-sm-6">

									<div class="col-sm-6">
										<div class="mb-4">
											<span class="d-block mb-1">Total Leaves</span>
											<h4>
												<asp:Label ID="lblTotalLeaves" runat="server"></asp:Label></h4>
										</div>
									</div>
									<div class="mb-4">
										<span class="d-block mb-1">Taken</span>
										<h4>
											<asp:Label ID="lblTaken" runat="server"></asp:Label></h4>
									</div>
								</div>
								<div class="col-sm-6">
									<div class="mb-4">
										<span class="d-block mb-1">Request</span>
										<h4>
											<asp:Label ID="lblRequest" runat="server"></asp:Label></h4>
									</div>
								</div>
								<div class="col-sm-6">
									<div class="mb-4">
										<span class="d-block mb-1">Absent</span>
										<h4>
											<asp:Label ID="lblAbsent2" runat="server"></asp:Label></h4>
									</div>
								</div>
								<div class="col-sm-6">
									<div class="mb-4">
										<span class="d-block mb-1">Worked Days</span>
										<h4>
											<asp:Label ID="lblWorked" runat="server"></asp:Label></h4>
									</div>
								</div>
								<div class="col-sm-12">
									<div>
										<a href="#" class="btn btn-dark w-100" data-bs-toggle="modal" data-bs-target="#add_leaves">Apply New Leave</a>
									</div>
								</div>
							</div>
						</div>
					</div>
				</div>
			</div>
			<div class="row">
				<div class="col-xl-4 d-flex">
					<div class="card flex-fill border-primary attendance-bg">
						<div class="card-body">
							<div class="mb-4 text-center">
								<h6 class="fw-medium text-gray-5 mb-1">Attendance</h6>
								<h4>
									<asp:Label ID="lblNow" runat="server"></asp:Label></h4>
							</div>
							<div class="attendance-circle-progress attendance-progress mx-auto mb-3" data-value='<%= TodayPct %>'>
								<span class="progress-left">
									<span class="progress-bar border-success"></span>
								</span>
								<span class="progress-right">
									<span class="progress-bar border-success"></span>
								</span>
								<div class="total-work-hours text-center w-100">
									<span class="fs-13 d-block mb-1">Total Hours</span>
									<h6>
										<asp:Label ID="lblTotalHours" runat="server"></asp:Label></h6>
								</div>
							</div>
							<div class="text-center">
								<div class="badge badge-dark badge-md mb-3">Production :
									<asp:Label ID="lblProduction" runat="server"></asp:Label>
									hrs</div>
								<h6 class="fw-medium d-flex align-items-center justify-content-center mb-4">
									<i class="ti ti-fingerprint text-primary me-1"></i>
									Punch In at
									<asp:Label ID="lblPunchIn" runat="server"></asp:Label>
								</h6>
								<a href="AttendanceEmployee.aspx" class="btn btn-primary w-100">Punch In / Out</a>
							</div>
						</div>
					</div>
				</div>
				<div class="col-xl-8 d-flex">
		<div class="row flex-fill">
			<div class="col-xl-3 col-md-6">
				<div class="card">
					<div class="card-body">
						<div class="pb-2">
							<span class="avatar avatar-sm bg-primary mb-2"><i class="ti ti-clock-stop"></i></span>
							<h2 class="mb-2"><asp:Label ID="lblToday" runat="server"></asp:Label> / <span class="fs-20 text-gray-5"> 9</span></h2>
							<p class="fw-medium text-truncate">Total Hours Today</p>
						</div>
					</div>
				</div>
			</div>
			<div class="col-xl-3 col-md-6">
				<div class="card">
					<div class="card-body">
						<div class="pb-2">
							<span class="avatar avatar-sm bg-dark mb-2"><i class="ti ti-clock-up"></i></span>
							<h2 class="mb-2"><asp:Label ID="lblWeek" runat="server"></asp:Label> / <span class="fs-20 text-gray-5"> 40</span></h2>
							<p class="fw-medium text-truncate">Total Hours Week</p>
						</div>
					</div>
				</div>
			</div>
			<div class="col-xl-3 col-md-6">
				<div class="card">
					<div class="card-body">
						<div class="pb-2">
							<span class="avatar avatar-sm bg-info mb-2"><i class="ti ti-calendar-up"></i></span>
							<h2 class="mb-2"><asp:Label ID="lblMonth" runat="server"></asp:Label> / <span class="fs-20 text-gray-5"> 160</span></h2>
							<p class="fw-medium text-truncate">Total Hours Month</p>
						</div>
					</div>
				</div>
			</div>
			<div class="col-xl-3 col-md-6">
				<div class="card">
					<div class="card-body">
						<div class="pb-2">
							<span class="avatar avatar-sm bg-pink mb-2"><i class="ti ti-calendar-star"></i></span>
							<h2 class="mb-2">
								<asp:Label ID="lblOvertime" runat="server"></asp:Label></h2>
							<p class="fw-medium text-truncate">Overtime this Month</p>
						</div>
					</div>
				</div>
			</div>
			<div class="col-md-12">
				<div class="card">
					<div class="card-body">
						<div class="row">
							<div class="col-xl-3">
								<p class="d-flex align-items-center mb-1"><i class="ti ti-point-filled text-dark-transparent me-1"></i>Total Working hours</p>
								<h3>
									<asp:Label ID="lblWork" runat="server"></asp:Label></h3>
							</div>
							<div class="col-xl-3">
								<p class="d-flex align-items-center mb-1"><i class="ti ti-point-filled text-success me-1"></i>Productive Hours</p>
								<h3>
									<asp:Label ID="lblProductive" runat="server"></asp:Label></h3>
							</div>
							<div class="col-xl-3">
								<p class="d-flex align-items-center mb-1"><i class="ti ti-point-filled text-warning me-1"></i>Break hours</p>
								<h3>
									<asp:Label ID="lblBreak" runat="server"></asp:Label></h3>
							</div>
							<div class="col-xl-3">
								<p class="d-flex align-items-center mb-1"><i class="ti ti-point-filled text-info me-1"></i>Overtime</p>
								<h3>
									<asp:Label ID="lblOT" runat="server"></asp:Label></h3>
							</div>
						</div>
					</div>
				</div>
			</div>
		</div>
				</div>
			</div>
			<div class="row">
				<div class="col-xl-6 d-flex">
					<div class="card flex-fill">
						<div class="card-header">
							<div class="d-flex align-items-center justify-content-between flex-wrap row-gap-2">
								<h5>Projects</h5>
								<div class="dropdown">
									<a href="javascript:void(0);" class="btn btn-white border-0 dropdown-toggle border btn-sm d-inline-flex align-items-center" data-bs-toggle="dropdown">
										Ongoing Projects
									</a>
									<ul class="dropdown-menu  dropdown-menu-end p-3">
										<li>
											<a href="javascript:void(0);" class="dropdown-item rounded-1">All Projects</a>
										</li>
										<li>
											<a href="javascript:void(0);" class="dropdown-item rounded-1">Ongoing Projects</a>
										</li>
									</ul>
								</div>
							</div>
						</div>
						<div class="card-body">
							<asp:Label ID="lblNoProjects" runat="server" Text="You are not in any project yet" CssClass="fs-13" Visible="false"></asp:Label>
							<div class="row">
								<asp:Repeater ID="rptMyProjects" runat="server">
									<ItemTemplate>
										<div class="col-md-6">
											<div class="card mb-4 shadow-none">
												<div class="card-body">
													<h6 class="mb-3"><%# Eval("ProjectName") %></h6>
													<div class="d-flex align-items-center mb-3">
														<span class="avatar bg-soft-primary rounded-circle"><i class="ti ti-user text-primary fs-16"></i></span>
														<div class="ms-2">
															<h6 class="fw-normal"><%# Eval("Leader") %></h6>
															<span class="fs-13 d-block">Project Leader</span>
														</div>
													</div>
													<div class="d-flex align-items-center mb-3">
														<span class="avatar bg-soft-primary rounded-circle"><i class="ti ti-calendar text-primary fs-16"></i></span>
														<div class="ms-2">
															<h6 class="fw-normal"><%# Eval("Deadline") %></h6>
															<span class="fs-13 d-block">Deadline</span>
														</div>
													</div>
													<div class="bg-transparent-light border border-dashed rounded p-2">
														<p class="mb-1">Tasks : <span class="text-gray-9"><%# Eval("CompletedTasks") %></span> /<%# Eval("TotalTasks") %></p>
														<div class="progress progress-xs w-100" role="progressbar">
															<div class="progress-bar bg-success" style='width: <%# Eval("Percent") %>%'></div>
														</div>
													</div>
												</div>
											</div>
										</div>
									</ItemTemplate>
								</asp:Repeater>
							</div>
						</div>
					</div>
				</div>
				<div class="col-xl-6 d-flex">
					<div class="card flex-fill">
						<div class="card-header">
							<div class="d-flex align-items-center justify-content-between flex-wrap row-gap-2">
								<h5>Tasks</h5>
								<div class="dropdown">
									<a href="javascript:void(0);" class="btn btn-white border-0 dropdown-toggle border btn-sm d-inline-flex align-items-center" data-bs-toggle="dropdown">
										All Projects
									</a>
									<ul class="dropdown-menu  dropdown-menu-end p-3">
										<li>
											<a href="javascript:void(0);" class="dropdown-item rounded-1">All Projects</a>
										</li>
										<li>
											<a href="javascript:void(0);" class="dropdown-item rounded-1">Ongoing Projects</a>
										</li>
									</ul>
								</div>
							</div>
						</div>
						<div class="card-body">
							<asp:Label ID="lblNoTasks" runat="server" Text="No open tasks in your projects" CssClass="fs-13" Visible="false"></asp:Label>
							<div class="list-group list-group-flush">
								<asp:Repeater ID="rptMyTasks" runat="server">
									<ItemTemplate>
										<div class="list-group-item border rounded mb-3 p-2">
											<div class="row align-items-center row-gap-3">
												<div class="col-md-8">
													<div class="d-flex align-items-center">
														<span><i class="ti ti-checklist me-2"></i></span>
														<div>
															<h4 class="fs-14 text-truncate"><%# Eval("Title") %></h4>
															<span class="fs-12">Deadline: <%# Eval("Deadline") %></span>
														</div>
													</div>
												</div>
												<div class="col-md-4">
													<div class="d-flex align-items-center justify-content-md-end">
														<span class='badge <%# Eval("BadgeClass") %> d-flex align-items-center'><i class="fas fa-circle fs-6 me-1"></i><%# Eval("Status") %></span>
													</div>
												</div>
											</div>
										</div>
									</ItemTemplate>
								</asp:Repeater>
							</div>
						</div>
					</div>
				</div>
			</div>
			<div class="row">
				<div class="col-xl-9 d-flex">
					<div class="card flex-fill">
						<div class="card-header">
							<div class="d-flex align-items-center justify-content-between flex-wrap row-gap-2">
								<h5>Performance</h5>
								<div class="dropdown">
									<a href="javascript:void(0);" class="btn btn-white border btn-sm d-inline-flex align-items-center" data-bs-toggle="dropdown">
										<i class="ti ti-calendar me-1"></i>2024
									</a>
									<ul class="dropdown-menu  dropdown-menu-end p-3">
										<li>
											<a href="javascript:void(0);" class="dropdown-item rounded-1">2024</a>
										</li>
										<li>
											<a href="javascript:void(0);" class="dropdown-item rounded-1">2023</a>
										</li>
										<li>
											<a href="javascript:void(0);" class="dropdown-item rounded-1">2022</a>
										</li>
									</ul>
								</div>
							</div>
						</div>
						<div class="card-body">
							<div class="bg-light d-flex align-items-center rounded p-2">
								<h3 class="me-2">
									<asp:Label ID="lblPerformance" runat="server"></asp:Label>%</h3>
								<span>average performance score</span>
							</div>
						</div>
					</div>
				</div>
			
				<div class="col-xl-3 d-flex">
					<div class="flex-fill">
						<div class="card card-bg-5 bg-dark mb-3">
							<div class="card-body">
								<div class="text-center">
									<h5 class="text-white mb-4">Team Birthday</h5>
									<asp:Label ID="lblNoBirthday" runat="server" Text="No birthdays today" CssClass="text-white" Visible="false"></asp:Label>
									<asp:Repeater ID="rptTeamBirthday" runat="server">
										<ItemTemplate>
											<div class="mb-3">
												<span class="avatar avatar-xl avatar-rounded mb-2">
													<img src='<%# string.IsNullOrEmpty(Eval("ProfilePicture").ToString()) ? ResolveUrl("~/Controller/assets/img/users/user-01.jpg") : ResolveUrl("~/" + Eval("ProfilePicture")) %>' alt="Img" />
												</span>
												<h6 class="text-white fw-medium mb-1"><%# Eval("Name") %></h6>
												<p><%# Eval("Designation") %></p>
											</div>
										</ItemTemplate>
									</asp:Repeater>
								</div>
							</div>
						</div>
					</div>
				</div>
			</div>
			<div class="row">
				<div class="col-xl-4 d-flex">
					<div class="card flex-fill">
						<div class="card-header">
							<div class="d-flex align-items-center justify-content-between flex-wrap">
								<h5>Team Members</h5>
								<div>
									<a href="#" class="btn btn-light btn-sm">View All</a>
								</div>
							</div>
						</div>
						<div class="card-body">
							<asp:Repeater ID="rptTeam" runat="server">
								<ItemTemplate>
									<div class="d-flex align-items-center justify-content-between mb-4">
										<div class="d-flex align-items-center">
											<span class="avatar flex-shrink-0">
												<img src='<%# string.IsNullOrEmpty(Eval("ProfilePicture").ToString()) ? ResolveUrl("~/Controller/assets/img/users/user-01.jpg") : ResolveUrl("~/" + Eval("ProfilePicture")) %>' class="rounded-circle border border-2" alt="img" />
											</span>
											<div class="ms-2">
												<h6 class="fs-14 fw-medium text-truncate mb-1"><%# Eval("Name") %></h6>
												<p class="fs-13"><%# Eval("Designation") %></p>
											</div>
										</div>
										<div class="d-flex align-items-center">
											<a href='tel:<%# Eval("Phone") %>' class="btn btn-light btn-icon btn-sm me-2"><i class="ti ti-phone fs-16"></i></a>
											<a href='mailto:<%# Eval("Email") %>' class="btn btn-light btn-icon btn-sm"><i class="ti ti-mail-bolt fs-16"></i></a>
										</div>
									</div>
								</ItemTemplate>
							</asp:Repeater>
						</div>
					</div>
				</div>
				<%--<div class="col-xl-4 d-flex">
					<div class="card flex-fill">
						<div class="card-header">
							<div class="d-flex align-items-center justify-content-between flex-wrap">
								<h5>Notifications</h5>
								<div>
									<a href="#" class="btn btn-light btn-sm">View All</a>
								</div>
							</div>
						</div>
						<div class="card-body">
							<div class="d-flex align-items-start mb-4">
								<a href="javascript:void(0);" class="avatar flex-shrink-0">
									<img src="assets/img/users/user-27.jpg" class="rounded-circle border border-2" alt="img">
								</a>
								<div class="ms-2">
									<h6 class="fs-14 fw-medium text-truncate mb-1">Lex Murphy requested access to UNIX </h6>
									<p class="fs-13 mb-2">Today at 9:42 AM</p>
									<div class="d-flex align-items-center">
										<a href="#" class="avatar avatar-sm border flex-shrink-0 me-2"><img src="assets/img/social/pdf-icon.svg" class="w-auto h-auto" alt="Img"></a>
										<h6 class="fw-normal"><a href="#">EY_review.pdf</a></h6>
									</div>
								</div>
							</div>
							<div class="d-flex align-items-start mb-4">
								<a href="javascript:void(0);" class="avatar flex-shrink-0">
									<img src="assets/img/users/user-28.jpg" class="rounded-circle border border-2" alt="img">
								</a>
								<div class="ms-2">
									<h6 class="fs-14 fw-medium text-truncate mb-1">Lex Murphy requested access to UNIX </h6>
									<p class="fs-13 mb-0">Today at 10:00 AM</p>
								</div>
							</div>
							<div class="d-flex align-items-start mb-4">
								<a href="javascript:void(0);" class="avatar flex-shrink-0">
									<img src="assets/img/users/user-29.jpg" class="rounded-circle border border-2" alt="img">
								</a>
								<div class="ms-2">
									<h6 class="fs-14 fw-medium text-truncate mb-1">Lex Murphy requested access to UNIX </h6>
									<p class="fs-13 mb-2">Today at 10:50 AM</p>
									<div class="d-flex align-items-center">
										<a href="#" class="btn btn-primary btn-sm me-2">Approve</a>
										<a href="#" class="btn btn-outline-primary btn-sm">Decline</a>
									</div>
								</div>
							</div>
							<div class="d-flex align-items-start mb-4">
								<a href="javascript:void(0);" class="avatar flex-shrink-0">
									<img src="assets/img/users/user-30.jpg" class="rounded-circle border border-2" alt="img">
								</a>
								<div class="ms-2">
									<h6 class="fs-14 fw-medium text-truncate mb-1">Lex Murphy requested access to UNIX </h6>
									<p class="fs-13 mb-0">Today at 12:00 PM</p>
								</div>
							</div>
							<div class="d-flex align-items-start">
								<a href="javascript:void(0);" class="avatar flex-shrink-0">
									<img src="assets/img/users/user-33.jpg" class="rounded-circle border border-2" alt="img">
								</a>
								<div class="ms-2">
									<h6 class="fs-14 fw-medium text-truncate mb-1">Lex Murphy requested access to UNIX </h6>
									<p class="fs-13 mb-0">Today at 05:00 PM</p>
								</div>
							</div>
						</div>
					</div>
				</div>
				<div class="col-xl-4 d-flex">
					<div class="card flex-fill">
						<div class="card-header">
							<div class="d-flex align-items-center justify-content-between flex-wrap row-gap-2">
								<h5>Meetings Schedule</h5>
								<div class="dropdown">
									<a href="javascript:void(0);" class="btn btn-white border btn-sm d-inline-flex align-items-center" data-bs-toggle="dropdown">
										<i class="ti ti-calendar me-1"></i>Today
									</a>
									<ul class="dropdown-menu  dropdown-menu-end p-3">
										<li>
											<a href="javascript:void(0);" class="dropdown-item rounded-1">Today</a>
										</li>
										<li>
											<a href="javascript:void(0);" class="dropdown-item rounded-1">This Month</a>
										</li>
										<li>
											<a href="javascript:void(0);" class="dropdown-item rounded-1">This Year</a>
										</li>
									</ul>
								</div>
							</div>
						</div>
						<div class="card-body schedule-timeline">
							<div class="d-flex align-items-start">
								<div class="d-flex align-items-center active-time">
									<span>09:25 AM</span>
									<span><i class="ti ti-point-filled text-primary fs-20"></i></span>
								</div>
								<div class="flex-fill ps-3 pb-4 timeline-flow">
									<div class="bg-light p-2 rounded">
										<p class="fw-medium text-gray-9 mb-1">Marketing Strategy Presentation</p>
										<span>Marketing</span>
									</div>
								</div>
							</div>
							<div class="d-flex align-items-start">
								<div class="d-flex align-items-center active-time">
									<span>09:20 AM</span>
									<span><i class="ti ti-point-filled text-secondary fs-20"></i></span>
								</div>
								<div class="flex-fill ps-3 pb-4 timeline-flow">
									<div class="bg-light p-2 rounded">
										<p class="fw-medium text-gray-9 mb-1">Design Review Hospital, doctors Management Project</p>
										<span>Review</span>
									</div>
								</div>
							</div>
							<div class="d-flex align-items-start">
								<div class="d-flex align-items-center active-time">
									<span>09:18 AM</span>
									<span><i class="ti ti-point-filled text-warning fs-20"></i></span>
								</div>
								<div class="flex-fill ps-3 pb-4 timeline-flow">
									<div class="bg-light p-2 rounded">
										<p class="fw-medium text-gray-9 mb-1">Birthday Celebration of Employee</p>
										<span>Celebration</span>
									</div>
								</div>
							</div>
							<div class="d-flex align-items-start">
								<div class="d-flex align-items-center active-time">
									<span>09:10 AM</span>
									<span><i class="ti ti-point-filled text-success fs-20"></i></span>
								</div>
								<div class="flex-fill ps-3 timeline-flow">
									<div class="bg-light p-2 rounded">
										<p class="fw-medium text-gray-9 mb-1">Update of Project Flow</p>
										<span>Development</span>
									</div>
								</div>
							</div>
						</div>
					</div>
				</div>--%>
			</div>

		<div class="footer d-sm-flex align-items-center justify-content-between border-top bg-white p-3">
			<p class="mb-0">2014 - 2025 &copy; SmartHR.</p>
			<p>Designed &amp; Developed By <a href="javascript:void(0);" class="text-primary">Dreams</a></p>
		</div>

	<!-- /Page Wrapper -->

	<!-- Add Leaves -->
	<div class="modal fade" id="add_leaves">
		<div class="modal-dialog modal-dialog-centered modal-md">
			<div class="modal-content">
				<div class="modal-header">
					<h4 class="modal-title">Apply Leave</h4>
					<button type="button" class="btn-close custom-btn-close" data-bs-dismiss="modal" aria-label="Close">
						<i class="ti ti-x"></i>
					</button>
				</div>
				<div class="modal-body pb-0">
					<div class="row">
						<div class="col-md-12">
							<div class="mb-3">
								<label class="form-label">Leave Type</label>
								<asp:DropDownList ID="ddlLeaveType" runat="server" CssClass="select"></asp:DropDownList>
							</div>
						</div>
						<div class="col-md-6">
							<div class="mb-3">
								<label class="form-label">From</label>
								<asp:TextBox ID="txtFrom" runat="server" TextMode="Date" CssClass="form-control"></asp:TextBox>
							</div>
						</div>
						<div class="col-md-6">
							<div class="mb-3">
								<label class="form-label">To</label>
								<asp:TextBox ID="txtTo" runat="server" TextMode="Date" CssClass="form-control"></asp:TextBox>
							</div>
						</div>
						<div class="col-md-12">
							<div class="mb-3">
								<label class="form-label">Reason</label>
								<asp:TextBox ID="txtReason" runat="server" TextMode="MultiLine" Rows="3" CssClass="form-control"></asp:TextBox>
							</div>
						</div>
					</div>
				</div>
				<div class="modal-footer">
					<button type="button" class="btn btn-light me-2" data-bs-dismiss="modal">Cancel</button>
					<asp:Button ID="btnApplyLeave" runat="server" Text="Apply" CssClass="btn btn-primary" OnClick="btnApplyLeave_Click" />
				</div>
			</div>
		</div>
	</div>
	<!-- /Add Leaves -->

	<%--<!-- Edit Task -->
	<div class="modal fade" id="edit_task">
		<div class="modal-dialog modal-dialog-centered">
			<div class="modal-content">
				<div class="modal-header">
					<h4 class="modal-title">Edit Task  </h4>
					<button type="button" class="btn-close custom-btn-close" data-bs-dismiss="modal" aria-label="Close">
						<i class="ti ti-x"></i>
					</button>
				</div>
				<div action="employee-dashboard.html">
					<div class="modal-body">
						<div class="row">
							<div class="col-12">
								<div class="mb-3">
									<label class="form-label">Todo Title</label>
									<input type="text" class="form-control" value="Patient appointment booking">
								</div>
							</div>
							<div class="col-md-6">
								<div class="mb-3">
									<label class="form-label">Due Date</label>
									<div class="input-icon-end position-relative">
										<input type="text" class="form-control datetimepicker" placeholder="dd/mm/yyyy">
										<span class="input-icon-addon">
											<i class="ti ti-calendar text-gray-7"></i>
										</span>
									</div>
								</div>
							</div>
							<div class="col-md-6">
								<div class="mb-3">
									<label class="form-label">Project</label>
									<select class="select">
										<option>Select</option>
										<option selected>Office Management</option>
										<option>Clinic Management </option>
										<option>Educational Platform</option>
									</select>
								</div>
							</div>
							<div class="col-md-12">
								<div class="mb-3">
									<label class="form-label me-2">Team Members</label>
									<input class="input-tags form-control" placeholder="Add new" type="text" data-role="tagsinput"  name="Label" value="Jerald,Andrew,Philip,Davis">
								</div>
							</div>
							<div class="col-md-6">
								<div class="mb-3">
									<label class="form-label">Tag</label>
									<select class="select">
										<option>Select</option>
										<option>Internal</option>
										<option selected>Projects</option>
										<option>Meetings</option>
										<option>Reminder</option>
									</select>
								</div>
							</div>
							<div class="col-md-6">
								<div class="mb-3">
									<label class="form-label">Status</label>
									<select class="select">
										<option>Select</option>
										<option selected>Inprogress</option>
										<option>Completed</option>
										<option>Pending</option>
										<option>Onhold</option>
									</select>
								</div>
							</div>
							<div class="col-md-12">
								<div class="mb-3">
									<label class="form-label">Priority</label>
									<select class="select">
										<option>Select</option>
										<option selected>Medium</option>
										<option>High</option>
										<option>Low</option>
									</select>
								</div>
							</div>
							<div class="col-md-12">
								<label class="form-label">Who Can See this Task?</label>
								<div class="d-flex align-items-center">
									<div class="form-check me-3">
										<input class="form-check-input" type="radio" name="flexRadioDefault" id="flexRadioDefault4">
										<label class="form-check-label text-dark" for="flexRadioDefault4">
											Public
										</label>
									</div>
									<div class="form-check me-3">
										<input class="form-check-input" type="radio" name="flexRadioDefault" id="flexRadioDefault5" checked="">
										<label class="form-check-label text-dark" for="flexRadioDefault5">
											Private
										</label>
									</div>
									<div class="form-check ">
										<input class="form-check-input" type="radio" name="flexRadioDefault" id="flexRadioDefault6">
										<label class="form-check-label text-dark" for="flexRadioDefault6">
											Admin Only
										</label>
									</div>
								</div>
							</div>
							<div class="col-lg-12">
								<div class="mb-3">
									<label class="form-label">Descriptions</label>
									<div class="summernote"></div>
								</div>
							</div>
							<div class="col-md-12">
								<label class="form-label">Upload Attachment</label>
								<div class="bg-light rounded p-2">
									<div class="profile-uploader border-bottom mb-2 pb-2">
										<div class="drag-upload-btn btn btn-sm btn-white border px-3">
											Select File
											<input type="file" class="form-control image-sign" multiple="">
										</div>
									</div>
									<div class="d-flex align-items-center justify-content-between border-bottom mb-2 pb-2">
										<div class="d-flex align-items-center">
											<h6 class="fs-12 fw-medium me-1">Logo.zip</h6>
											<span class="badge badge-soft-info">21MB </span>
										</div>
										<a href="#" class="btn btn-sm btn-icon"><i class="ti ti-trash"></i></a>
									</div>
									<div class="d-flex align-items-center justify-content-between">
										<div class="d-flex align-items-center">
											<h6 class="fs-12 fw-medium me-1">Files.zip</h6>
											<span class="badge badge-soft-info">25MB </span>
										</div>
										<a href="#" class="btn btn-sm btn-icon"><i class="ti ti-trash"></i></a>
									</div>
								</div>
							</div>
						</div>
					</div>
					<div class="modal-footer">
						<button type="button" class="btn btn-light me-2" data-bs-dismiss="modal">Cancel</button>
						<button type="submit" class="btn btn-primary">Save</button>
					</div>
				</div>
			</div>
		</div>
	</div>
	<!-- /Edit Task -->

	<!-- Delete Modal -->
	<div class="modal fade" id="delete_modal">
		<div class="modal-dialog modal-dialog-centered">
			<div class="modal-content">
				<div class="modal-body text-center">
					<span class="avatar avatar-xl bg-transparent-danger text-danger mb-3">
						<i class="ti ti-trash-x fs-36"></i>
					</span>
					<h4 class="mb-1">Confirm Delete</h4>
					<p class="mb-3">You want to delete all the marked items, this cant be undone once you delete.</p>
					<div class="d-flex justify-content-center">
						<a href="javascript:void(0);" class="btn btn-light me-3" data-bs-dismiss="modal">Cancel</a>
						<a href="employee-dashboard.html" class="btn btn-danger">Yes, Delete</a>
					</div>
				</div>
			</div>
		</div>
	</div>
	<!-- /Delete Modal -->--%>


		<div id="leave-data" class="d-none" data-values='<%= LeaveDonutJson %>'></div>

		<script>
window.addEventListener('load', function () {
    var el = document.querySelector('#leaves-donut');
    var box = document.getElementById('leave-data');
    // Read the externally loaded ApexCharts library without a typed Window property lookup.
    var ApexChartsLibrary = Reflect.get(window, 'ApexCharts');
    if (!el || !box || !ApexChartsLibrary) { return; }

    var values = JSON.parse(box.getAttribute('data-values') || '[0,0,0]');
    var total = values[0] + values[1] + values[2];

    // order: On time, Late, Absent
    var series = values;
    var colors = ['#111827', '#03C95A', '#E70D0D'];
    var labels = ['On time', 'Late', 'Absent'];

    // No attendance yet: show a grey ring
    if (total === 0) {
        series = [1];
        colors = ['#E5E7EB'];
        labels = ['No data'];
    }

    var chart = new ApexChartsLibrary(el, {
        chart: { height: 255, type: 'donut', toolbar: { show: false } },
        series: series,
        labels: labels,
        colors: colors,
        dataLabels: { enabled: false },
        legend: { show: false },
        tooltip: { enabled: total !== 0 },
        responsive: [{ breakpoint: 480, options: { chart: { width: 200 } } }]
    });
    chart.render();
});
</script><!-- /Page Wrapper -->




	</asp:Content>
