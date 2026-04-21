global using OfficeOpenXml;
global using CsvHelper;
global using CsvHelper.Configuration;
global using CsvHelper.TypeConversion;
global using Polly;
global using Polly.Retry;

global using System;
global using System.Data;
global using System.Collections.Generic;
global using System.Linq;
global using System.Threading;
global using System.Threading.Tasks;
global using System.Text;
global using System.Globalization;
global using System.Net;
global using System.Net.Mail;
global using System.Drawing;
global using System.Security.Cryptography;
global using System.Security.Claims;
global using System.Text.Json;
global using System.IdentityModel.Tokens.Jwt;
global using System.Text.RegularExpressions;

global using EduPay.Application.Abstractions;
global using EduPay.Application.Common.Logging;
global using EduPay.Application.Common.Interfaces;
global using EduPay.Application.Common.Models;
global using EduPay.Application.Common;

global using EduPay.Infrastructure.Adapters;
global using EduPay.Infrastructure.Data;
global using EduPay.Infrastructure.Logging;
global using EduPay.Infrastructure.Security;
global using EduPay.Infrastructure.Repositories;
global using EduPay.Infrastructure.Services;
global using EduPay.Infrastructure.Reporting.StudentList;

global using EduPay.Domain.Constants;
global using EduPay.Domain.Entities;
global using EduPay.Domain.Enums;

global using Microsoft.EntityFrameworkCore;
global using Microsoft.Extensions.Configuration;
global using Microsoft.Extensions.DependencyInjection;
global using Microsoft.AspNetCore.Http;
global using Microsoft.Extensions.Logging;
global using Microsoft.Extensions.Options;
global using Microsoft.Extensions.Caching.Distributed;
global using Microsoft.Extensions.Caching.Memory;
global using Microsoft.IdentityModel.Tokens;
global using Microsoft.EntityFrameworkCore.Migrations;

global using DevExpress.Drawing;
global using DevExpress.Drawing.Printing;
global using DevExpress.XtraReports.UI;
global using DevExpress.XtraReports.Services;
global using DevExpress.Utils;
global using DevExpress.XtraPrinting;