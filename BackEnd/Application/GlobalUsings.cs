global using MediatR;
global using FluentValidation;
global using FluentValidation.Results;

global using EduPay.Domain.Entities;
global using EduPay.Domain.Enums;
global using EduPay.Domain.Constants;
global using SchoolEntity = EduPay.Domain.Entities.School;

global using EduPay.Application.Common.Models;
global using EduPay.Application.Common.Interfaces;
global using EduPay.Application.Common.Logging;
global using EduPay.Application.Common.Exceptions;
global using EduPay.Application.Common;

global using EduPay.Application.Features.AcademicYears.Dtos;
global using EduPay.Application.Features.AcademicYears.Commands;
global using EduPay.Application.Features.AcademicYears.Queries;

global using EduPay.Application.Features.Auth.Dtos;
global using EduPay.Application.Features.Auth.Commands;
global using EduPay.Application.Features.Auth.Queries;

global using EduPay.Application.Features.Classes.Dtos;
global using EduPay.Application.Features.Classes.Commands;
global using EduPay.Application.Features.Classes.Queries;

global using EduPay.Application.Features.Students.Dtos;
global using EduPay.Application.Features.Students.Commands;
global using EduPay.Application.Features.Students.Queries;

global using EduPay.Application.Features.Grades.Dtos;
global using EduPay.Application.Features.Grades.Commands;
global using EduPay.Application.Features.Grades.Queries;

global using EduPay.Application.Features.Reports.Commands;
global using EduPay.Application.Features.Reports.Queries;
global using EduPay.Application.Features.Reports.Dtos;

global using EduPay.Application.Features.School.Commands;
global using EduPay.Application.Features.School.Dtos;
global using EduPay.Application.Features.School.Queries;

global using EduPay.Application.Features.Teachers.Dtos;
global using EduPay.Application.Features.Teachers.Commands;
global using EduPay.Application.Features.Teachers.Queries;

global using EduPay.Application.Abstractions;

global using System;
global using System.Collections.Generic;
global using System.Linq;
global using System.Threading;
global using System.Threading.Tasks;
global using System.Security.Claims;
global using System.Security.Cryptography;
global using System.Text.RegularExpressions;
global using System.Reflection;

global using Microsoft.EntityFrameworkCore;
global using Microsoft.AspNetCore.Http;
global using Microsoft.Extensions.Logging;
global using Microsoft.Extensions.DependencyInjection;