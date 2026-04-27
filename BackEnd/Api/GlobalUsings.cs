global using Carter;
global using MediatR;
global using FluentValidation;   
global using Serilog;
global using Hangfire;
global using Hangfire.PostgreSql;

global using EduPay.Application.Features.AcademicYears.Commands;
global using EduPay.Application.Features.AcademicYears.Dtos;
global using EduPay.Application.Features.AcademicYears.Queries;

global using EduPay.Application.Features.Auth.Commands;
global using EduPay.Application.Features.Auth.Dtos;

global using EduPay.Application.Features.Classes.Commands;
global using EduPay.Application.Features.Classes.Dtos;
global using EduPay.Application.Features.Classes.Queries;

global using EduPay.Application.Features.Grades.Commands;
global using EduPay.Application.Features.Grades.Dtos;
global using EduPay.Application.Features.Grades.Queries;

global using EduPay.Application.Features.Reports.Dtos;
global using EduPay.Application.Features.Reports.Queries;

global using EduPay.Application.Features.School.Commands;
global using EduPay.Application.Features.School.Dtos;
global using EduPay.Application.Features.School.Queries;

global using EduPay.Application.Features.Students.Commands;
global using EduPay.Application.Features.Students.Dtos;
global using EduPay.Application.Features.Students.Queries;

global using EduPay.Application.Features.Teachers.Commands;
global using EduPay.Application.Features.Teachers.Dtos;
global using EduPay.Application.Features.Teachers.Queries;

global using EduPay.Application.Common.Logging;
global using EduPay.Application.Common.Exceptions;
global using EduPay.Application.Common.Interfaces;
global using EduPay.Application.Common.Behaviors;
global using EduPay.Application.Common.Models;
global using EduPay.Application.Common;
global using EduPay.Application;

global using EduPay.Infrastructure;

global using EduPay.Api.Infrastructure;
global using EduPay.Api.Middleware;
global using EduPay.Api;

global using Microsoft.AspNetCore.Mvc;
global using Microsoft.AspNetCore.RateLimiting;
global using Microsoft.AspNetCore.Http.HttpResults;
global using Microsoft.EntityFrameworkCore;
global using Microsoft.AspNetCore.Authentication.JwtBearer;
global using Microsoft.IdentityModel.Tokens;

global using DevExpress.XtraReports.Web.Extensions;
global using DevExpress.XtraReports.UI;
global using DevExpress.AspNetCore.Reporting.WebDocumentViewer;
global using DevExpress.AspNetCore.Reporting.WebDocumentViewer.Native.Services;
global using DevExpress.AspNetCore;
global using DevExpress.AspNetCore.Reporting;
global using DevExpress.XtraReports.Web.WebDocumentViewer;

global using System.ComponentModel.DataAnnotations;
global using System.Net;
global using System.Text;

global using EduPay.Domain.Entities;
global using EduPay.Domain.Enums;

global using EduPay.Infrastructure.Data;
global using EduPay.Infrastructure.Security;
global using EduPay.Infrastructure.Reporting.StudentList;
