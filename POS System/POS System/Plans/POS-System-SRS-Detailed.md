# Software Requirements Specification (SRS)
## Point of Sale (POS) System

**Version:** 1.0  
**Date:** October 18, 2025  
**Prepared by:** [Development Team]  
**Organization:** [Company Name]  
**Document Status:** Draft for Review

---

## Revision History

| Version | Date | Author | Description | Approved By |
|---------|------|--------|-------------|-------------|
| 1.0 | October 18, 2025 | Development Team | Initial SRS Document | Pending |

---

## Table of Contents

1. [Introduction](#1-introduction)
2. [Overall Description](#2-overall-description)
3. [External Interface Requirements](#3-external-interface-requirements)
4. [System Features](#4-system-features)
5. [Other Nonfunctional Requirements](#5-other-nonfunctional-requirements)
6. [Other Requirements](#6-other-requirements)
7. [Appendices](#appendices)

---

## 1. Introduction

### 1.1 Purpose

This Software Requirements Specification (SRS) document provides a comprehensive description of the implementation requirements for a desktop-based Point of Sale (POS) System. The system is designed using **WinUI 3 framework**, **.NET 8 (C#)**, and **SQLite database** with **SQLCipher encryption**.

The document is intended for:
- Software developers and architects responsible for system implementation
- Quality assurance teams for test case development
- Project managers for scope and timeline management
- Stakeholders and business analysts for requirement validation
- Database administrators for schema implementation

This SRS covers Version 1.0 of the POS System, which includes core functionality for retail operations, inventory management, customer relationship management, employee management, and subscription-based licensing.

### 1.2 Document Conventions

**Priority Levels:**
- **High Priority (H):** Critical functionality required for system operation
- **Medium Priority (M):** Important features that enhance system usability
- **Low Priority (L):** Optional features that can be deferred to future releases

**Naming Conventions:**
- **REQ-XXX:** Functional Requirements
- **NFR-XXX:** Non-Functional Requirements
- **UC-XXX:** Use Case Identifiers
- **DB-XXX:** Database Entity Identifiers

**Typography:**
- `Code elements` appear in monospace font
- **Bold text** indicates emphasis or important terms
- *Italic text* indicates references to other documents or sections

All requirement statements follow the **EARS (Easy Approach to Requirements Syntax)** format:
- "When [event], the system shall [response]"
- "The system shall [requirement]"

### 1.3 Intended Audience and Reading Suggestions

**For Developers:**
- Read sections 3 (External Interfaces), 4 (System Features), and Appendix B (Analysis Models)
- Focus on functional requirements (REQ-XXX) and technical constraints

**For Project Managers:**
- Read sections 1 (Introduction), 2 (Overall Description), and 4 (System Features)
- Focus on scope, assumptions, dependencies, and feature priorities

**For QA/Testing Teams:**
- Read sections 4 (System Features) and 5 (Non-functional Requirements)
- Use functional requirements for test case development
- Reference use cases in Appendix B

**For Business Stakeholders:**
- Read sections 1 (Introduction), 2 (Overall Description), and 4.1-4.11 (Feature Summaries)
- Focus on product perspective, user classes, and business rules

**For Database Administrators:**
- Read section 6 (Database Requirements) and Appendix B (ERD and Schema)
- Focus on data models, relationships, and integrity constraints

### 1.4 Product Scope

The POS System is a comprehensive desktop application designed to streamline retail operations for small to medium-sized businesses including retail stores, restaurants, cafes, and service-based businesses.

**Primary Objectives:**
- Accelerate transaction processing with average checkout time under 30 seconds
- Provide real-time inventory tracking with automatic stock level updates
- Enable data-driven decision making through comprehensive reporting
- Ensure secure data management with AES-256 encryption
- Implement flexible subscription-based licensing model

**Benefits:**
- **Operational Efficiency:** Reduces manual processes and human errors
- **Cost Reduction:** Eliminates paper-based record keeping
- **Improved Customer Experience:** Faster checkout and loyalty program integration
- **Business Intelligence:** Real-time insights into sales trends and inventory
- **Scalability:** Modular architecture supports future enhancements

**Out of Scope for Version 1.0:**
- Cloud synchronization and multi-device support
- E-commerce platform integration
- Mobile companion applications
- Advanced AI-based analytics and forecasting
- Integration with third-party accounting software (planned for v2.0)

### 1.5 References

1. IEEE Std 830-1998, "IEEE Recommended Practice for Software Requirements Specifications"
2. ISO/IEC/IEEE 29148:2018, "Systems and software engineering — Life cycle processes — Requirements engineering"
3. Microsoft WinUI 3 Documentation: https://docs.microsoft.com/windows/apps/winui/
4. SQLite Documentation: https://www.sqlite.org/docs.html
5. SQLCipher Encryption Documentation: https://www.zetetic.net/sqlcipher/
6. PCI DSS Security Standards: https://www.pcisecuritystandards.org/
7. GDPR Compliance Guidelines: https://gdpr.eu/
8. .NET 8 Framework Documentation: https://docs.microsoft.com/dotnet/

---

## 2. Overall Description

### 2.1 Product Perspective

The POS System is a new, self-contained desktop application designed to replace manual or outdated cash register systems. It operates as a standalone system with the following architectural components:

**System Context:**

```
┌─────────────────────────────────────────────────┐
│              External Systems                    │
├─────────────────────────────────────────────────┤
│  • Barcode Scanners (USB/Serial)               │
│  • Receipt Printers (USB/Network)              │
│  • Cash Drawers (RJ-11/USB)                    │
│  • Card Payment Terminals (USB/Network)        │
│  • Customer Display Units                       │
└─────────────────────────────────────────────────┘
                      ↕
┌─────────────────────────────────────────────────┐
│           POS System (WinUI Desktop)            │
├─────────────────────────────────────────────────┤
│  • Presentation Layer (XAML/WinUI)             │
│  • Business Logic Layer (C# Services)          │
│  • Data Access Layer (EF Core)                 │
│  • Licensing Module (Subscription)             │
└─────────────────────────────────────────────────┘
                      ↕
┌─────────────────────────────────────────────────┐
│         Data Storage (SQLite + SQLCipher)       │
└─────────────────────────────────────────────────┘
```

**Major Interfaces:**
- User Interface: WinUI 3 touch-optimized desktop application
- Hardware Interface: USB/Serial communication with peripherals
- Data Interface: Encrypted SQLite database with automatic backups
- Network Interface: HTTPS for license validation (minimal online dependency)

### 2.2 Product Functions

The POS System provides the following high-level functionality:

**Transaction Management:**
- Process sales transactions with multiple payment methods
- Apply discounts, promotions, and tax calculations
- Generate and print receipts
- Handle refunds and exchanges
- Support for partial payments and layaway

**Inventory Control:**
- Real-time stock level tracking
- Automatic inventory updates after transactions
- Low-stock alerts and reorder notifications
- Batch and expiry date management
- Product categorization and barcode management

**Customer Relationship Management:**
- Customer profile management
- Purchase history tracking
- Loyalty points and rewards programs
- Targeted promotions and marketing

**Employee Management:**
- User authentication and role-based access control
- Sales performance tracking
- Commission calculations
- Shift management and time tracking

**Financial Operations:**
- Multi-payment method processing
- Cash drawer management
- Daily cash reconciliation
- Expense tracking
- Tax reporting

**Reporting and Analytics:**
- Real-time sales dashboards
- Inventory turnover reports
- Customer analytics
- Employee performance reports
- Financial summaries and profit analysis

**Purchase Management:**
- Supplier database management
- Purchase order creation and tracking
- Goods receipt processing
- Supplier payment management

**System Administration:**
- License activation and validation
- Subscription management
- Database backup and restore
- Audit trail and activity logging
- System configuration

### 2.3 User Classes and Characteristics

| User Class | Technical Expertise | Frequency of Use | Critical Functions | Training Required |
|------------|---------------------|------------------|-------------------|-------------------|
| **Cashier** | Low | Daily (8+ hours) | Sales processing, receipt printing, payment handling | 2-4 hours |
| **Store Manager** | Medium | Daily (4-6 hours) | Inventory management, reporting, employee oversight | 1 day |
| **Administrator** | High | Weekly | System configuration, user management, licensing | 2 days |
| **Accountant** | Medium | Daily (2-4 hours) | Financial reports, tax reporting, reconciliation | 4 hours |
| **Inventory Clerk** | Low-Medium | Daily (4-8 hours) | Stock updates, purchase orders, supplier management | 4 hours |

**User Priorities:**
1. **Most Important:** Cashier (directly impacts customer experience)
2. **Important:** Store Manager, Inventory Clerk
3. **Less Critical:** Administrator, Accountant

**User Characteristics:**
- **Cashiers:** Require simple, intuitive interface with minimal training
- **Managers:** Need comprehensive reporting and analytical capabilities
- **Administrators:** Require full system access and configuration options

### 2.4 Operating Environment

**Hardware Requirements:**
- **Minimum Configuration:**
  - Processor: Intel Core i3 (8th Gen) or AMD Ryzen 3 equivalent
  - RAM: 4 GB
  - Storage: 20 GB available space
  - Display: 1280x720 resolution, touch-capable (optional)
  - Network: Internet connection for license validation only

- **Recommended Configuration:**
  - Processor: Intel Core i5 (10th Gen) or AMD Ryzen 5 equivalent
  - RAM: 8 GB
  - Storage: 50 GB SSD
  - Display: 1920x1080 resolution, multi-touch capable
  - Network: Stable internet for updates and license management

**Software Requirements:**
- **Operating System:** Windows 10 version 1809 or later, Windows 11
- **Framework:** .NET 8 Runtime (included in installer)
- **Database:** SQLite 3.35+ with SQLCipher 4.5+ (embedded)

**Peripheral Devices:**
- Barcode scanners (USB, Serial, or Wireless)
- Thermal receipt printers (ESC/POS compatible)
- Cash drawers (RJ-11 or USB interface)
- Customer display units (secondary monitor or dedicated device)
- Payment terminals (optional, for card processing)

**Network Environment:**
- Primarily operates offline
- Requires internet connectivity only for:
  - Initial license activation
  - Subscription renewals
  - Software updates
  - Optional: Remote backup (future feature)

### 2.5 Design and Implementation Constraints

**Technology Constraints:**
- Must be developed using WinUI 3 and .NET 8 (C#)
- Database must be SQLite with SQLCipher encryption
- Must support Windows 10 (1809+) and Windows 11 only
- Cannot use cloud-dependent features in v1.0

**Regulatory and Policy Constraints:**
- Must comply with PCI DSS standards for payment data handling
- Must adhere to GDPR regulations for customer data privacy
- Must maintain detailed audit logs for financial transactions
- Tax calculations must be configurable per regional requirements

**Hardware Limitations:**
- Must operate efficiently on minimum hardware specification
- Database size limited by SQLite maximum (281 TB theoretical, 100 GB practical)
- Must support common barcode scanner protocols (USB HID, Serial)
- Receipt printing limited to ESC/POS compatible printers

**Security Constraints:**
- Database must be encrypted at rest (AES-256)
- User passwords must be hashed with bcrypt or Argon2
- Sensitive data must not be logged in plain text
- Session timeout after 15 minutes of inactivity

**Interface Constraints:**
- Must follow Microsoft Fluent Design System guidelines
- Interface must be navigable by keyboard, mouse, and touch
- Must support high-DPI displays (125%, 150%, 200% scaling)

**Performance Constraints:**
- Transaction processing must complete within 2 seconds
- Database queries must return results within 500ms
- Application startup time must not exceed 5 seconds
- Receipt printing must begin within 1 second of transaction completion

**Development Standards:**
- Code must follow Microsoft C# coding conventions
- Must implement MVVM architectural pattern
- Must include XML documentation for all public APIs
- Must achieve minimum 70% code coverage with unit tests

### 2.6 User Documentation

The following user documentation will be delivered with the system:

**1. Installation Guide**
- System requirements checklist
- Step-by-step installation instructions
- Peripheral device setup procedures
- Initial configuration wizard guide
- Troubleshooting common installation issues

**2. User Manual**
- **Quick Start Guide:** Getting started in 10 minutes
- **Role-Based Guides:**
  - Cashier Operations Manual
  - Manager Operations Manual
  - Administrator Operations Manual
- Feature-by-feature instructions with screenshots
- Keyboard shortcuts reference
- FAQ section

**3. Online Help System**
- Context-sensitive help (F1 key)
- Searchable help database
- Video tutorials for common tasks
- Troubleshooting wizard

**4. Administrator Guide**
- System architecture overview
- Configuration options and best practices
- Database backup and restore procedures
- User management and security
- Licensing and subscription management
- Performance tuning guide

**5. API Documentation** (for future integrations)
- REST API reference (future feature)
- Database schema documentation
- Integration guidelines

**Documentation Formats:**
- **Print:** PDF format for printing
- **Online:** Integrated HTML help system
- **Video:** MP4 tutorials (5-10 minutes each)

**Documentation Languages:**
- English (primary)
- Additional languages available as plugins (future feature)

### 2.7 Assumptions and Dependencies

**Assumptions:**

1. **Hardware:**
   - Users have access to compatible Windows PC meeting minimum specifications
   - Peripheral devices (scanners, printers) use standard protocols
   - Reliable power supply with UPS backup for critical operations

2. **User Skills:**
   - Cashiers have basic computer literacy
   - Administrators have Windows system administration experience
   - Users will complete initial training before system deployment

3. **Network:**
   - Internet connectivity available for initial activation
   - Network stability sufficient for periodic license validation
   - Firewall allows HTTPS outbound connections on port 443

4. **Business Environment:**
   - Business has consistent product catalog structure
   - Tax regulations are stable during development
   - Business operates during defined hours (for shift management)

5. **Data:**
   - Product data can be imported from CSV/Excel files
   - Existing customer data (if any) is available in structured format
   - Historical sales data migration is not required for v1.0

**Dependencies:**

1. **Third-Party Components:**
   - Microsoft .NET 8 Runtime availability and stability
   - SQLite and SQLCipher library updates and security patches
   - WinUI 3 framework bug fixes and updates
   - Windows OS update compatibility

2. **Development Tools:**
   - Visual Studio 2022 or later for development
   - Entity Framework Core 8 for database operations
   - NuGet package availability for dependencies

3. **External Services:**
   - Online licensing server availability (99% uptime SLA)
   - Code signing certificate validity
   - Update server availability for software updates

4. **Hardware Vendors:**
   - Continued support for ESC/POS printer protocol
   - USB HID driver support for barcode scanners
   - Standard COM port support for cash drawers

5. **Standards Bodies:**
   - PCI DSS standards remain stable
   - SQLite file format backward compatibility
   - Windows API stability

**Risks Related to Dependencies:**
- .NET framework deprecation or breaking changes (Low risk)
- SQLite encryption vulnerabilities (Medium risk, mitigated by updates)
- Hardware peripheral obsolescence (Medium risk)
- Windows OS major updates breaking compatibility (Medium risk)
- Licensing server downtime (Low risk, grace period implemented)

---

## 3. External Interface Requirements

### 3.1 User Interfaces

#### 3.1.1 General UI Requirements

**REQ-UI-001:** The system shall implement Microsoft Fluent Design System guidelines for visual consistency.

**REQ-UI-002:** The system shall support three display modes:
- Standard Mode: 1920x1080 and above
- Compact Mode: 1280x720 minimum
- Touch Mode: Optimized for touch displays with larger touch targets (minimum 44x44 pixels)

**REQ-UI-003:** The system shall support keyboard navigation for all functions with visible focus indicators.

**REQ-UI-004:** The system shall provide context-sensitive help accessible via F1 key.

**REQ-UI-005:** The system shall display error messages using consistent formatting:
- Error icon (red)
- Clear description of the problem
- Suggested action to resolve
- Option to view details or contact support

**REQ-UI-006:** The system shall implement a responsive layout that adapts to window resizing.

**REQ-UI-007:** The system shall support high-DPI displays at 125%, 150%, and 200% scaling.

#### 3.1.2 Main Application Windows

**Login Window:**
- Username and password fields
- "Remember me" option
- "Forgot password" link
- Company logo display
- License status indicator

**Dashboard (Main Window):**
- Navigation menu (left sidebar or top menu bar)
- Quick access buttons for common functions
- Real-time sales summary widget
- Low stock alerts notification area
- System status indicators
- User profile menu (top-right corner)

**Sales/Transaction Window:**
- Product search bar with autocomplete
- Barcode scan input field (always focused)
- Shopping cart/item list view
- Running total display (large, prominent)
- Payment method selection buttons
- Customer selection dropdown
- Quick discount/promotion buttons
- Receipt preview pane

**Inventory Management Window:**
- Product list with search and filter
- Category tree view (left panel)
- Product details form (right panel)
- Bulk import/export buttons
- Low stock warnings highlighted

**Reports Dashboard:**
- Report type selection menu
- Date range selector
- Filter criteria panel
- Report preview area
- Export buttons (Excel, PDF, Print)

#### 3.1.3 UI Constraints

**REQ-UI-008:** The system shall display all currency values in the configured format (e.g., $1,234.56).

**REQ-UI-009:** The system shall use color coding consistently:
- Green: Success, positive values, in-stock
- Red: Errors, negative values, out-of-stock
- Yellow/Orange: Warnings, low stock
- Blue: Information, neutral actions

**REQ-UI-010:** The system shall support customizable themes (Light and Dark modes).

**REQ-UI-011:** The system shall display loading indicators for operations exceeding 1 second.

**REQ-UI-012:** The system shall implement keyboard shortcuts for power users:
- Ctrl+N: New transaction
- Ctrl+F: Search products
- Ctrl+P: Print
- F1: Help
- F5: Refresh
- Escape: Cancel/Close

### 3.2 Hardware Interfaces

#### 3.2.1 Barcode Scanner Interface

**REQ-HW-001:** The system shall support USB HID barcode scanners using standard keyboard wedge protocol.

**REQ-HW-002:** The system shall support serial (RS-232) barcode scanners via COM port communication.

**REQ-HW-003:** The system shall process scanned barcodes in standard formats:
- UPC-A (12 digits)
- EAN-13 (13 digits)
- Code 39
- Code 128
- QR Codes (for product lookup)

**REQ-HW-004:** The system shall provide audible and visual feedback upon successful barcode scan.

**REQ-HW-005:** The system shall handle invalid or unrecognized barcodes by displaying error message and allowing manual entry.

#### 3.2.2 Receipt Printer Interface

**REQ-HW-006:** The system shall support thermal receipt printers using ESC/POS command protocol.

**REQ-HW-007:** The system shall support printers connected via:
- USB interface
- Network (TCP/IP) connection
- Serial (RS-232) port

**REQ-HW-008:** The system shall detect printer status:
- Ready
- Out of paper
- Cover open
- Offline/Error

**REQ-HW-009:** The system shall queue print jobs if printer is temporarily unavailable.

**REQ-HW-010:** The system shall support configurable receipt formats:
- Paper width: 58mm, 80mm
- Print density: Standard, High quality
- Logo printing (bitmap image at header)

#### 3.2.3 Cash Drawer Interface

**REQ-HW-011:** The system shall support cash drawers connected via:
- RJ-11/RJ-12 connection through receipt printer
- Direct USB connection

**REQ-HW-012:** The system shall send open command to cash drawer:
- Upon successful cash transaction
- Manual open via authorized user action
- After cash tender amount entry

**REQ-HW-013:** The system shall log all cash drawer open events with timestamp and user ID.

#### 3.2.4 Customer Display Interface

**REQ-HW-014:** The system shall support customer-facing secondary displays:
- VFD (Vacuum Fluorescent Display)
- LCD/LED displays
- Secondary monitor (extended desktop)

**REQ-HW-015:** The system shall display on customer display:
- Item name and price as scanned
- Running total
- Amount tendered and change due
- Marketing messages when idle

**REQ-HW-016:** The system shall support display connection via:
- USB
- Serial (RS-232)
- Secondary monitor output

#### 3.2.5 Payment Terminal Interface

**REQ-HW-017:** The system shall interface with payment terminals via:
- USB connection
- Network (TCP/IP) connection

**REQ-HW-018:** The system shall support standard payment terminal protocols for:
- Credit/Debit card processing
- Contactless payments (NFC)
- EMV chip card transactions

**REQ-HW-019:** The system shall never store complete card numbers (PCI DSS compliance).

**REQ-HW-020:** The system shall log payment terminal transactions with masked card details.

### 3.3 Software Interfaces

#### 3.3.1 Database Interface

**REQ-SW-001:** The system shall interface with SQLite database version 3.35 or higher.

**REQ-SW-002:** The system shall use SQLCipher 4.5+ for database encryption with AES-256 algorithm.

**REQ-SW-003:** The system shall use Entity Framework Core 8 as the ORM layer.

**REQ-SW-004:** The system shall implement database connection pooling for performance optimization.

**REQ-SW-005:** The system shall handle database locking using:
- Read locks for queries
- Write locks for updates
- Timeout of 30 seconds before error

**REQ-SW-006:** The system shall maintain database journal for transaction rollback capability.

**REQ-SW-007:** The system shall support database backup to:
- Local file system
- External storage (USB drives, network shares)

**REQ-SW-008:** The system shall validate database integrity on startup using SQLite PRAGMA integrity_check.

#### 3.3.2 Operating System Interface

**REQ-SW-009:** The system shall use Windows Registry for storing:
- Installation path
- License key information
- Application settings

**REQ-SW-010:** The system shall use Windows Event Log for logging critical errors and warnings.

**REQ-SW-011:** The system shall respect Windows power management settings and handle:
- Sleep/Hibernate events
- Shutdown/Restart requests
- Session lock events

**REQ-SW-012:** The system shall use Windows Credential Manager for secure storage of encrypted database password.

**REQ-SW-013:** The system shall integrate with Windows printer spooler for receipt printing.

#### 3.3.3 Licensing Server Interface

**REQ-SW-014:** The system shall communicate with licensing server via HTTPS REST API.

**REQ-SW-015:** The system shall send hardware ID (hashed) for license validation:
- Motherboard serial number
- MAC address of primary network adapter
- Windows installation ID

**REQ-SW-016:** The system shall validate license:
- On initial activation
- Every 7 days for online validation
- Upon application startup (offline grace period: 30 days)

**REQ-SW-017:** The system shall handle licensing server communication failures gracefully:
- Retry 3 times with exponential backoff
- Allow offline operation within grace period
- Display warning when grace period is nearing expiration

**REQ-SW-018:** The API endpoints shall be:
- POST /api/activate (license activation)
- GET /api/validate (license validation)
- POST /api/renew (subscription renewal)

### 3.4 Communications Interfaces

#### 3.4.1 Network Protocols

**REQ-COM-001:** The system shall use HTTPS (TLS 1.2 or higher) for all internet communications.

**REQ-COM-002:** The system shall validate SSL certificates for all external connections.

**REQ-COM-003:** The system shall support proxy server configuration for corporate networks.

**REQ-COM-004:** The system shall implement timeout of 30 seconds for network requests.

**REQ-COM-005:** The system shall handle network connectivity loss gracefully without data loss.

#### 3.4.2 Data Exchange Formats

**REQ-COM-006:** The system shall use JSON format for API communications.

**REQ-COM-007:** The system shall support CSV format for data import/export:
- Product catalogs
- Customer lists
- Sales reports
- Inventory reports

**REQ-COM-008:** The system shall support Excel (.xlsx) format for report exports.

**REQ-COM-009:** The system shall generate PDF format for:
- Invoices/Receipts
- Financial reports
- Inventory reports

#### 3.4.3 Security Requirements

**REQ-COM-010:** The system shall encrypt all sensitive data transmitted over network using TLS 1.2+.

**REQ-COM-011:** The system shall not transmit unencrypted sensitive information (passwords, card data).

**REQ-COM-012:** The system shall implement API authentication using bearer tokens.

**REQ-COM-013:** The system shall log all external communication attempts with timestamp and result.

---

## 4. System Features

### 4.1 Sales & Billing Module

**Priority:** High  
**Description:** Core transaction processing functionality enabling cashiers to process sales, apply discounts, handle payments, and generate receipts.

#### 4.1.1 Description and Priority

The Sales & Billing module is the primary interface for customer transactions. It supports multiple payment methods, real-time inventory deduction, discount application, and receipt generation. This module is **High Priority** as it directly impacts customer service and revenue generation.

**Business Value:** Enables fast, accurate transaction processing reducing checkout time and improving customer satisfaction.

**Risk Level:** High - System downtime directly impacts sales operations.

#### 4.1.2 Stimulus/Response Sequences

**Use Case UC-001: Process Sale Transaction**

**Actor:** Cashier, Customer  
**Trigger:** Customer brings items to checkout counter

**Main Success Scenario:**
1. Cashier initiates new transaction
2. System displays empty transaction screen
3. Cashier scans product barcode OR searches product manually
4. System retrieves product details and adds to cart
5. System displays item name, price, quantity, and running total
6. Cashier repeats steps 3-5 for all items
7. Cashier selects payment method (Cash/Card/UPI/Other)
8. Customer provides payment
9. System validates payment
10. System deducts items from inventory
11. System generates receipt
12. System prints receipt
13. System opens cash drawer (if cash payment)
14. Transaction complete

**Alternate Flows:**

**A1: Product Not Found**
- At step 3, if barcode not found:
  - System prompts for manual product entry
  - Cashier enters product code manually
  - System searches by code
  - If found, continue to step 4
  - If not found, system displays error and allows manager override

**A2: Insufficient Stock**
- At step 4, if product quantity = 0:
  - System displays "Out of Stock" warning
  - System allows manager override to sell with negative stock
  - System logs exception event

**A3: Apply Discount**
- After step 6:
  - Cashier selects discount option
  - System displays discount types (percentage, fixed amount, coupon)
  - Cashier enters discount details
  - System validates discount authorization level
  - System recalculates total
  - Continue to step 7

**A4: Payment Failure**
- At step 9, if payment validation fails:
  - System displays error message
  - System prompts for alternate payment method
  - Return to step 7

**A5: Printer Error**
- At step 12, if printer offline:
  - System queues receipt for printing
  - System displays "Receipt Pending" notification
  - System allows transaction to complete
  - Receipt prints when printer becomes available

#### 4.1.3 Functional Requirements

**REQ-SAL-001:** The system shall allow cashiers to initiate a new transaction by clicking "New Sale" button or pressing Ctrl+N.

**REQ-SAL-002:** When a barcode is scanned, the system shall search the product database and retrieve product details within 500ms.

**REQ-SAL-003:** The system shall add products to the transaction cart with the following details:
- Product name
- SKU/Barcode
- Unit price
- Quantity
- Line total (unit price × quantity)
- Applicable taxes

**REQ-SAL-004:** The system shall allow cashiers to modify quantity of line items before payment.

**REQ-SAL-005:** The system shall allow cashiers to remove line items from transaction before payment.

**REQ-SAL-006:** The system shall calculate and display running total after each item addition/modification.

**REQ-SAL-007:** The system shall support the following discount types:
- Percentage discount (e.g., 10% off)
- Fixed amount discount (e.g., $5 off)
- Coupon codes
- Promotional discounts (automatic based on product/category)

**REQ-SAL-008:** When a discount is applied, the system shall:
- Validate user authorization level
- Recalculate transaction total
- Display original price, discount amount, and final price
- Log discount application with user ID

**REQ-SAL-009:** The system shall calculate applicable taxes based on:
- Product tax category
- Customer type (regular/tax-exempt)
- Configured tax rates

**REQ-SAL-010:** The system shall support the following payment methods:
- Cash
- Credit/Debit Card
- UPI/Digital Wallets
- Store Credit
- Gift Cards
- Split Payment (combination of methods)

**REQ-SAL-011:** When cash payment is selected, the system shall:
- Prompt for tendered amount
- Calculate change due
- Display change amount prominently
- Open cash drawer after confirming transaction

**REQ-SAL-012:** When card payment is selected, the system shall:
- Initiate payment terminal interface
- Display "Processing..." message
- Wait for payment confirmation (timeout: 60 seconds)
- Handle approval or decline response

**REQ-SAL-013:** The system shall allow split payments across multiple methods with running balance display.

**REQ-SAL-014:** Upon successful payment, the system shall:
- Mark transaction as complete
- Deduct quantities from inventory
- Update customer purchase history (if customer selected)
- Generate unique transaction ID
- Create receipt record

**REQ-SAL-015:** The system shall generate receipts containing:
- Store name, address, contact information
- Store logo (if configured)
- Transaction ID
- Date and time
- Cashier name
- Customer name (if loyalty member)
- Itemized list (product name, quantity, unit price, line total)
- Subtotal
- Tax breakdown by rate
- Discounts applied
- Total amount
- Payment method and amount tendered
- Change given (if cash)
- Loyalty points earned (if applicable)
- Footer message (e.g., "Thank you for your business!")

**REQ-SAL-016:** The system shall print receipts automatically upon transaction completion to configured default printer.

**REQ-SAL-017:** The system shall allow reprint of receipts using transaction ID for up to 90 days.

**REQ-SAL-018:** The system shall support "Park Sale" functionality to temporarily save incomplete transactions and resume later.

**REQ-SAL-019:** The system shall prevent transaction completion if:
- Total amount is zero or negative
- No payment method selected
- Payment amount is less than total due

**REQ-SAL-020:** The system shall log all transaction events including:
- Transaction start time
- Items added/removed
- Discounts applied
- Payment attempts (success/failure)
- Transaction completion time
- User ID

### 4.2 Inventory Management Module

**Priority:** High  
**Description:** Comprehensive inventory tracking system managing product catalog, stock levels, categories, and reorder processes.

#### 4.2.1 Description and Priority

The Inventory Management module maintains the product database, tracks stock levels in real-time, alerts for low stock situations, and manages product lifecycle. This is **High Priority** as accurate inventory is critical for sales operations and business planning.

**Business Value:** Prevents stockouts, reduces excess inventory, enables data-driven purchasing decisions.

**Risk Level:** Medium - Inventory inaccuracies can lead to lost sales or excess holding costs.

#### 4.2.2 Stimulus/Response Sequences

**Use Case UC-002: Add New Product**

**Actor:** Manager, Inventory Clerk  
**Trigger:** New product arrival or catalog expansion

**Main Success Scenario:**
1. User selects "Add Product" option
2. System displays product entry form
3. User enters product details (name, SKU, barcode, category, price, etc.)
4. User specifies initial stock quantity
5. User saves product
6. System validates required fields
7. System checks for duplicate SKU/barcode
8. System saves product to database
9. System generates product ID
10. System displays success message
11. Product appears in product list

**Alternate Flows:**

**A1: Duplicate Product**
- At step 7, if SKU or barcode already exists:
  - System displays "Duplicate product" error
  - System highlights existing product
  - User can edit existing or cancel

**A2: Import Multiple Products**
- User selects "Import from CSV/Excel"
- System displays file browser
- User selects file
- System validates file format
- System previews first 10 rows
- User confirms import
- System processes all rows
- System displays import summary (success count, error count)
- System generates error log for failed imports

#### 4.2.3 Functional Requirements

**REQ-INV-001:** The system shall maintain a product database with the following attributes:
- Product ID (auto-generated, unique)
- Product name
- Description
- SKU (Stock Keeping Unit)
- Barcode (UPC/EAN)
- Category ID (foreign key)
- Supplier ID (foreign key)
- Unit of measure (pieces, kg, liters, etc.)
- Unit cost (purchase price)
- Unit price (selling price)
- Markup percentage
- Tax category
- Stock quantity
- Reorder level
- Reorder quantity
- Minimum stock level
- Expiry date (for perishables)
- Date added
- Last updated
- Active/Inactive status

**REQ-INV-002:** The system shall organize products into hierarchical categories up to 3 levels deep.

**REQ-INV-003:** The system shall support product variants (e.g., size, color) as separate SKUs linked to parent product.

**REQ-INV-004:** When a sale transaction is completed, the system shall automatically deduct sold quantities from inventory.

**REQ-INV-005:** When stock quantity falls below reorder level, the system shall:
- Flag product as "Low Stock"
- Display alert on dashboard
- Optionally generate automatic purchase order suggestion

**REQ-INV-006:** The system shall allow manual stock adjustments with the following information:
- Adjustment type (addition, subtraction, correction)
- Quantity adjusted
- Reason for adjustment
- User ID and timestamp
- Reference document (optional)

**REQ-INV-007:** The system shall log all inventory transactions:
- Type (sale, purchase, adjustment, return)
- Product ID
- Quantity change
- Before and after quantities
- Timestamp
- User ID
- Reference transaction ID

**REQ-INV-008:** The system shall support batch tracking for products requiring traceability:
- Batch/Lot number
- Manufacturing date
- Expiry date
- Quantity per batch

**REQ-INV-009:** The system shall alert when products are approaching expiry (configurable days before expiry).

**REQ-INV-010:** The system shall support barcode generation for products without barcodes using Code128 or EAN-13 format.

**REQ-INV-011:** The system shall allow bulk product import via CSV with the following columns:
- SKU, Name, Description, Barcode, Category, Unit Cost, Unit Price, Quantity, Reorder Level

**REQ-INV-012:** The system shall allow bulk product export to CSV and Excel formats.

**REQ-INV-013:** The system shall provide search functionality by:
- Product name (partial match)
- SKU (exact match)
- Barcode (exact match)
- Category

**REQ-INV-014:** The system shall provide filter options:
- By category
- By supplier
- By stock status (in-stock, low-stock, out-of-stock)
- By active/inactive status

**REQ-INV-015:** The system shall display inventory dashboard showing:
- Total products count
- Total inventory value (sum of quantity × unit cost)
- Low stock items count
- Out of stock items count
- Top 10 selling products
- Slow-moving products (no sales in last 90 days)

**REQ-INV-016:** The system shall support product images (up to 5 images per product, max 2MB each).

**REQ-INV-017:** The system shall enforce unique constraints on SKU and Barcode fields.

**REQ-INV-018:** The system shall allow products to be marked as inactive without deletion to preserve historical data.

**REQ-INV-019:** The system shall support product bundling (selling multiple products as single item).

**REQ-INV-020:** The system shall track inventory movements with audit trail including:
- Movement type
- Source location
- Destination location
- Quantity moved
- User and timestamp

### 4.3 Purchase Management Module

**Priority:** Medium  
**Description:** Supplier relationship and purchase order management for inventory replenishment.

#### 4.3.1 Description and Priority

The Purchase Management module handles supplier database, purchase order creation, goods receipt, and supplier payment tracking. This is **Medium Priority** as it supports inventory operations but is not customer-facing.

**Business Value:** Streamlines procurement process, maintains supplier relationships, ensures stock availability.

**Risk Level:** Low - Disruptions impact stock replenishment but not immediate sales.

#### 4.3.2 Functional Requirements

**REQ-PUR-001:** The system shall maintain a supplier database with:
- Supplier ID (auto-generated)
- Supplier name
- Contact person
- Email address
- Phone number
- Address
- Payment terms
- Credit limit
- Active/Inactive status
- Date added

**REQ-PUR-002:** The system shall allow creation of purchase orders with:
- PO number (auto-generated)
- Supplier ID
- PO date
- Expected delivery date
- Status (Draft, Sent, Received, Closed, Cancelled)
- Line items (Product ID, Quantity, Unit Cost)
- Subtotal, Tax, Total amount
- Notes/Comments

**REQ-PUR-003:** The system shall track purchase order status:
- Draft (being created)
- Sent (sent to supplier)
- Partially Received (some items received)
- Fully Received (all items received)
- Closed (completed)
- Cancelled

**REQ-PUR-004:** When goods are received, the system shall:
- Allow selection of purchase order
- Display expected items and quantities
- Allow entry of received quantities
- Update purchase order status
- Increase inventory quantities
- Record receipt date and receiving user

**REQ-PUR-005:** The system shall allow partial receipts with backorder tracking.

**REQ-PUR-006:** The system shall generate purchase order documents for printing or emailing to suppliers.

**REQ-PUR-007:** The system shall track supplier payments:
- Invoice number
- Invoice date
- Amount due
- Amount paid
- Payment date
- Payment method
- Outstanding balance

**REQ-PUR-008:** The system shall display supplier performance metrics:
- Total purchase value
- Number of orders
- Average delivery time
- Order fulfillment rate

**REQ-PUR-009:** The system shall generate automatic purchase order suggestions based on:
- Products below reorder level
- Average sales velocity
- Lead time

**REQ-PUR-010:** The system shall support multiple suppliers for same product with preferred supplier designation.

### 4.4 Reporting & Analytics Module

**Priority:** High  
**Description:** Comprehensive reporting system providing business intelligence through sales, inventory, financial, and customer analytics.

#### 4.4.1 Description and Priority

The Reporting module generates actionable insights from transaction and operational data. This is **High Priority** for management decision-making and business planning.

**Business Value:** Enables data-driven decisions, identifies trends, optimizes operations.

**Risk Level:** Low - Report delays do not impact operations but reduce business visibility.

#### 4.4.2 Functional Requirements

**REQ-REP-001:** The system shall provide the following report categories:
- Sales Reports
- Inventory Reports
- Financial Reports
- Customer Reports
- Employee Reports

**REQ-REP-002:** Sales Reports shall include:
- Daily Sales Summary
- Sales by Product
- Sales by Category
- Sales by Payment Method
- Sales by Cashier
- Hourly Sales Trend
- Sales Comparison (period over period)

**REQ-REP-003:** Inventory Reports shall include:
- Current Stock Levels
- Low Stock Alert Report
- Out of Stock Report
- Inventory Valuation
- Stock Movement Report
- Dead Stock Report (no movement in 90+ days)
- Expiry Alert Report

**REQ-REP-004:** Financial Reports shall include:
- Profit & Loss Statement
- Cash Flow Report
- Daily Cash Reconciliation
- Tax Liability Report
- Expense Report
- Payment Method Summary

**REQ-REP-005:** Customer Reports shall include:
- Customer Purchase History
- Top Customers by Revenue
- Loyalty Points Summary
- Customer Growth Report

**REQ-REP-006:** Employee Reports shall include:
- Sales by Employee
- Employee Performance Metrics
- Shift Summary
- Commission Report

**REQ-REP-007:** All reports shall support date range filtering with preset options:
- Today
- Yesterday
- This Week
- Last Week
- This Month
- Last Month
- This Quarter
- This Year
- Custom Date Range

**REQ-REP-008:** The system shall allow report export in the following formats:
- Excel (.xlsx)
- PDF
- CSV

**REQ-REP-009:** The system shall display reports with preview before export or print.

**REQ-REP-010:** The system shall provide dashboard widgets showing:
- Today's sales total
- Number of transactions
- Average transaction value
- Top selling products
- Low stock alerts
- Recent transactions list

**REQ-REP-011:** Dashboard metrics shall update in real-time as transactions occur.

**REQ-REP-012:** The system shall allow report scheduling for automatic generation (future feature placeholder).

**REQ-REP-013:** The system shall display charts/graphs for visual representation:
- Bar charts for category-wise sales
- Line charts for sales trends
- Pie charts for payment method distribution

**REQ-REP-014:** The system shall calculate key performance indicators (KPIs):
- Average transaction value
- Transactions per hour
- Conversion rate
- Inventory turnover ratio
- Gross profit margin

**REQ-REP-015:** Reports shall include summary statistics:
- Total records
- Sum, Average, Min, Max values
- Percentage distributions

### 4.5 Customer Relationship Management (CRM) Module

**Priority:** Medium  
**Description:** Customer database management with purchase history, loyalty programs, and targeted marketing capabilities.

#### 4.5.1 Functional Requirements

**REQ-CRM-001:** The system shall maintain customer database with:
- Customer ID (auto-generated)
- Customer name
- Email address
- Phone number
- Date of birth
- Address
- Customer type (Regular, VIP, Wholesale)
- Registration date
- Total purchase amount (lifetime)
- Last purchase date
- Loyalty points balance
- Active/Inactive status

**REQ-CRM-002:** The system shall allow customer selection during transactions for:
- Purchase history tracking
- Loyalty point accumulation
- Personalized discounts

**REQ-CRM-003:** The system shall implement loyalty program with configurable rules:
- Points per currency unit spent (e.g., 1 point per $1)
- Point redemption ratio (e.g., 100 points = $1 discount)
- Point expiry period

**REQ-CRM-004:** When a loyalty customer makes a purchase, the system shall:
- Calculate earned points based on transaction total
- Add points to customer balance
- Display points earned on receipt

**REQ-CRM-005:** The system shall allow loyalty points redemption as discount during transaction.

**REQ-CRM-006:** The system shall display customer purchase history showing:
- Transaction date
- Products purchased
- Amount spent
- Payment method

**REQ-CRM-007:** The system shall categorize customers based on purchase frequency:
- New (1-2 purchases)
- Regular (3-10 purchases)
- Loyal (10+ purchases)
- Inactive (no purchase in last 90 days)

**REQ-CRM-008:** The system shall support customer segmentation for targeted promotions:
- By purchase amount
- By product category preference
- By last purchase date

**REQ-CRM-009:** The system shall allow bulk customer import from CSV file.

**REQ-CRM-010:** The system shall export customer lists with filter options.

**REQ-CRM-011:** The system shall support customer feedback collection (text notes).

**REQ-CRM-012:** The system shall calculate customer lifetime value (CLV).

**REQ-CRM-013:** The system shall identify top customers by revenue contribution.

**REQ-CRM-014:** The system shall provide customer search by:
- Name (partial match)
- Phone number
- Email address
- Customer ID

**REQ-CRM-015:** The system shall allow merging duplicate customer records with administrator approval.

### 4.6 Employee Management Module

**Priority:** Medium  
**Description:** User account management, role-based access control, and employee performance tracking.

#### 4.6.1 Functional Requirements

**REQ-EMP-001:** The system shall maintain employee database with:
- Employee ID (auto-generated)
- Employee name
- Username (unique)
- Password (hashed)
- Email address
- Phone number
- Role (Cashier, Manager, Administrator, Accountant, Inventory Clerk)
- Hire date
- Status (Active, Inactive, Suspended)
- Last login date

**REQ-EMP-002:** The system shall implement role-based access control (RBAC) with predefined roles:

| Role | Permissions |
|------|-------------|
| Cashier | Process sales, view product catalog, generate receipts |
| Inventory Clerk | Manage inventory, create purchase orders, receive goods |
| Manager | All Cashier + Inventory Clerk permissions, view reports, manage employees |
| Accountant | View financial reports, manage expenses, reconcile cash |
| Administrator | Full system access, user management, system configuration, licensing |

**REQ-EMP-003:** The system shall require login at application startup with:
- Username and password
- Option to remember username (not password)
- Failed login attempt limit (5 attempts, then 15-minute lockout)

**REQ-EMP-004:** The system shall enforce password complexity requirements:
- Minimum 8 characters
- At least one uppercase letter
- At least one lowercase letter
- At least one number
- At least one special character

**REQ-EMP-005:** The system shall force password change every 90 days for Administrator role.

**REQ-EMP-006:** The system shall implement session timeout after 15 minutes of inactivity.

**REQ-EMP-007:** The system shall log all user authentication events:
- Login attempts (success/failure)
- Logout events
- Session timeouts
- Password changes

**REQ-EMP-008:** The system shall track employee performance metrics:
- Number of transactions processed
- Total sales amount
- Average transaction value
- Transaction time (average)

**REQ-EMP-009:** The system shall support shift management:
- Clock in/out functionality
- Shift start and end times
- Break time tracking

**REQ-EMP-010:** The system shall calculate employee commissions based on configurable rules:
- Percentage of sales
- Fixed amount per transaction
- Tiered commission structure

**REQ-EMP-011:** The system shall allow Administrators to:
- Create new user accounts
- Modify user roles and permissions
- Activate/Deactivate user accounts
- Reset user passwords

**REQ-EMP-012:** The system shall display currently logged-in user name in application header.

**REQ-EMP-013:** The system shall allow password self-service reset via security questions (future feature).

**REQ-EMP-014:** The system shall restrict sensitive operations (discounts, refunds, voids) to authorized roles only.

**REQ-EMP-015:** The system shall log all privileged operations with user ID and timestamp.

### 4.7 Payment Processing Module

**Priority:** High  
**Description:** Multi-method payment handling with security compliance and transaction validation.

#### 4.7.1 Functional Requirements

**REQ-PAY-001:** The system shall support the following payment methods:
- Cash
- Credit Card
- Debit Card
- UPI/Digital Wallet
- Store Credit
- Gift Card
- Check

**REQ-PAY-002:** For cash payments, the system shall:
- Accept tendered amount input
- Calculate change due
- Display change prominently
- Open cash drawer upon transaction completion

**REQ-PAY-003:** For card payments, the system shall:
- Initiate payment terminal connection
- Send transaction amount to terminal
- Display "Processing Payment" status
- Receive approval/decline response
- Store last 4 digits of card number only (PCI DSS compliance)
- Store transaction approval code

**REQ-PAY-004:** The system shall support split payments across multiple payment methods.

**REQ-PAY-005:** The system shall validate that total payment received equals or exceeds transaction total.

**REQ-PAY-006:** The system shall handle overpayment by:
- Calculating excess amount
- Offering refund or store credit option

**REQ-PAY-007:** The system shall process refunds with the following rules:
- Refund to original payment method
- Require manager authorization for refunds over configurable amount
- Generate refund receipt

**REQ-PAY-008:** The system shall support partial refunds (selected items only).

**REQ-PAY-009:** The system shall maintain payment method configuration:
- Enable/Disable payment methods
- Set payment method priority
- Configure payment terminal settings

**REQ-PAY-010:** The system shall never store complete card numbers or CVV codes (PCI DSS compliance).

**REQ-PAY-011:** The system shall encrypt card transaction data in database using AES-256.

**REQ-PAY-012:** The system shall log all payment attempts:
- Payment method
- Amount
- Success/Failure status
- Error codes (if failed)
- Timestamp

**REQ-PAY-013:** The system shall handle payment terminal connection failures by:
- Displaying error message
- Offering manual card entry option (if supported)
- Allowing transaction to be parked for later completion

**REQ-PAY-014:** The system shall support tip/gratuity addition (for restaurant/service businesses).

**REQ-PAY-015:** The system shall maintain cash drawer balance tracking with:
- Opening balance
- Cash received
- Change given
- Expected balance

### 4.8 Accounting Module

**Priority:** Medium  
**Description:** Financial transaction management, expense tracking, and reconciliation.

#### 4.8.1 Functional Requirements

**REQ-ACC-001:** The system shall automatically record financial entries for:
- Sales transactions (revenue)
- Purchase orders (expenses)
- Payment receipts
- Refunds

**REQ-ACC-002:** The system shall maintain a chart of accounts with categories:
- Revenue (Sales, Service Fees)
- Cost of Goods Sold (Purchases)
- Expenses (Rent, Utilities, Salaries, Supplies)
- Assets (Cash, Inventory)
- Liabilities (Accounts Payable)

**REQ-ACC-003:** The system shall track expenses with:
- Expense ID
- Date
- Category
- Description
- Amount
- Payment method
- Receipt/Invoice reference
- Entered by (user ID)

**REQ-ACC-004:** The system shall support daily cash reconciliation:
- Display expected cash balance
- Allow entry of counted cash amount
- Calculate variance (over/short)
- Require manager approval if variance exceeds threshold

**REQ-ACC-005:** The system shall generate Profit & Loss statement showing:
- Total revenue
- Cost of goods sold
- Gross profit
- Operating expenses
- Net profit

**REQ-ACC-006:** The system shall calculate tax liabilities by:
- Tax type (Sales Tax, VAT, GST)
- Tax rate
- Taxable amount
- Total tax collected
- Tax remittance due date

**REQ-ACC-007:** The system shall generate tax reports for filing:
- Sales tax collected by period
- Tax by jurisdiction (if applicable)
- Exempted sales
- Detailed transaction listing

**REQ-ACC-008:** The system shall track accounts payable:
- Supplier invoices
- Due dates
- Payment status
- Aging report (30, 60, 90+ days)

**REQ-ACC-009:** The system shall export financial data in formats compatible with:
- Excel (for manual processing)
- CSV (for import to accounting software)

**REQ-ACC-010:** The system shall maintain audit trail for all financial transactions with:
- Transaction type
- Date and time
- User ID
- Before and after values (for modifications)
- Reference transaction ID

**REQ-ACC-011:** The system shall calculate key financial ratios:
- Gross profit margin
- Net profit margin
- Inventory turnover ratio
- Return on investment (ROI)

**REQ-ACC-012:** The system shall support bank reconciliation:
- Import bank statement (CSV)
- Match transactions
- Identify discrepancies

**REQ-ACC-013:** The system shall allow fiscal year configuration for annual reports.

**REQ-ACC-014:** The system shall restrict modification of financial transactions after configured period (e.g., 7 days).

**REQ-ACC-015:** The system shall generate year-end closing reports for accounting purposes.

### 4.9 Integration Module

**Priority:** Low  
**Description:** API layer for future integrations and data exchange with external systems.

#### 4.9.1 Functional Requirements

**REQ-INT-001:** The system shall provide REST API endpoints for:
- Product catalog access
- Sales transaction data
- Inventory levels
- Customer information

**REQ-INT-002:** The system shall implement API authentication using:
- API keys
- OAuth 2.0 (future)

**REQ-INT-003:** The system shall support data export for:
- E-commerce platforms (product sync)
- Accounting software (transaction export)
- Email marketing tools (customer export)

**REQ-INT-004:** The system shall implement webhook notifications for:
- Low stock alerts
- New sales
- Customer registrations

**REQ-INT-005:** The system shall provide import mechanisms for:
- Product catalogs from suppliers
- Customer lists
- Price updates

**REQ-INT-006:** The system shall log all API access attempts with:
- Endpoint accessed
- Request parameters
- Response status
- IP address
- Timestamp

**REQ-INT-007:** The system shall implement rate limiting on API endpoints (100 requests per minute).

**REQ-INT-008:** The system shall validate API requests for:
- Required parameters
- Data type validation
- Authorization level

**REQ-INT-009:** The system shall support batch operations via API for:
- Bulk product updates
- Inventory adjustments
- Price changes

**REQ-INT-010:** The system shall provide API documentation (OpenAPI/Swagger format).

### 4.10 Audit Trail Module

**Priority:** Medium  
**Description:** Comprehensive activity logging for compliance, security, and troubleshooting.

#### 4.10.1 Functional Requirements

**REQ-AUD-001:** The system shall log the following event categories:
- User authentication (login, logout, failed attempts)
- Transaction operations (sales, refunds, voids)
- Data modifications (product changes, price updates, inventory adjustments)
- Administrative actions (user creation, permission changes, configuration updates)
- System events (startup, shutdown, errors)

**REQ-AUD-002:** Each audit log entry shall contain:
- Event ID (unique identifier)
- Event timestamp (date and time)
- Event type/category
- User ID (who performed the action)
- Event description
- Before value (for modifications)
- After value (for modifications)
- IP address (if applicable)
- Result (success/failure)

**REQ-AUD-003:** The system shall log transaction voids with:
- Original transaction ID
- Void reason
- Authorizing user ID
- Timestamp

**REQ-AUD-004:** The system shall log price overrides with:
- Product ID
- Original price
- Override price
- Reason
- Authorizing user ID

**REQ-AUD-005:** The system shall log inventory adjustments with:
- Product ID
- Adjustment type
- Quantity change
- Reason
- User ID

**REQ-AUD-006:** The system shall store audit logs in encrypted format.

**REQ-AUD-007:** The system shall retain audit logs for minimum 7 years.

**REQ-AUD-008:** The system shall provide audit log search functionality by:
- Date range
- Event type
- User ID
- Event category

**REQ-AUD-009:** The system shall generate audit reports showing:
- User activity summary
- Failed login attempts
- Transaction modifications
- Administrative actions

**REQ-AUD-010:** The system shall prevent modification or deletion of audit logs (immutable logs).

**REQ-AUD-011:** The system shall archive old audit logs (older than 1 year) to separate database for performance.

**REQ-AUD-012:** The system shall alert administrators for suspicious activities:
- Multiple failed login attempts
- Unusual transaction patterns
- Unauthorized access attempts

**REQ-AUD-013:** The system shall export audit logs for compliance reporting in CSV and PDF formats.

**REQ-AUD-014:** The system shall log system errors with:
- Error type
- Error message
- Stack trace
- User context
- Timestamp

**REQ-AUD-015:** The system shall integrate audit logs with Windows Event Log for critical errors.

### 4.11 Subscription & Activation System

**Priority:** High  
**Description:** License management, subscription validation, and activation control.

#### 4.11.1 Functional Requirements

**REQ-SUB-001:** The system shall support the following subscription plans:

| Plan | Duration | Features | Price |
|------|----------|----------|-------|
| Trial | 14 Days | Basic POS + Limited Inventory (100 products max) | Free |
| Basic | 1 Month | Core POS + Inventory | TBD |
| Standard | 3 Months | POS + Reports + CRM | TBD |
| Premium | 12 Months | Full Access | TBD |

**REQ-SUB-002:** Upon first launch, the system shall display activation wizard with options:
- Enter license key
- Start trial period
- Purchase license (opens website)

**REQ-SUB-003:** The system shall generate unique hardware ID based on:
- Motherboard serial number
- Primary MAC address
- Windows installation ID

**REQ-SUB-004:** During activation, the system shall:
- Validate license key format
- Send activation request to licensing server (HTTPS)
- Include hardware ID and license key
- Receive activation response (success/failure)
- Store activation token locally (encrypted)

**REQ-SUB-005:** The system shall validate license on:
- Application startup
- Every 7 days (online validation)
- When performing premium feature actions

**REQ-SUB-006:** The system shall allow offline operation with the following grace periods:
- 30 days since last successful online validation
- After grace period, premium features are disabled
- Basic transaction features remain available

**REQ-SUB-007:** The system shall display license status in application:
- Active (green indicator)
- Expiring Soon (yellow, 7 days before expiry)
- Expired (red)
- Grace Period (orange)

**REQ-SUB-008:** When license is nearing expiry (7 days), the system shall:
- Display renewal reminder on startup
- Show notification banner
- Provide "Renew Now" button linking to renewal page

**REQ-SUB-009:** When license expires, the system shall:
- Disable premium features
- Allow viewing existing data (read-only mode)
- Display prominent expiry message
- Block new transaction creation

**REQ-SUB-010:** The system shall enforce feature restrictions based on plan:
- **Trial:** Max 100 products, 500 transactions
- **Basic:** Unlimited products, basic reports only
- **Standard:** Full reports, CRM features
- **Premium:** All features including API access

**REQ-SUB-011:** The system shall support license transfer to new hardware:
- Maximum 2 transfers per year
- Requires deactivation on old hardware
- Approval from licensing server

**REQ-SUB-012:** The system shall prevent license key sharing by:
- Binding license to hardware ID
- Detecting simultaneous usage
- Revoking license upon violation

**REQ-SUB-013:** The system shall store license information locally in encrypted format.

**REQ-SUB-014:** Administrators shall be able to:
- View license details (plan, expiry date, features)
- Deactivate current installation
- Check for license updates

**REQ-SUB-015:** The system shall log all licensing events:
- Activation attempts
- Validation checks
- Feature access denials
- Renewal actions

---

## 5. Other Nonfunctional Requirements

### 5.1 Performance Requirements

**NFR-PER-001:** The system shall process sales transactions with average completion time under 2 seconds from payment confirmation to receipt generation.

**NFR-PER-002:** The system shall load the main application window within 5 seconds on recommended hardware configuration.

**NFR-PER-003:** Database queries shall return results within 500 milliseconds for 95% of queries.

**NFR-PER-004:** The system shall support concurrent operation of up to 10 POS terminals accessing shared database without performance degradation.

**NFR-PER-005:** Product search results shall appear within 300 milliseconds of barcode scan.

**NFR-PER-006:** Report generation shall complete within 10 seconds for date ranges up to 1 year.

**NFR-PER-007:** The system shall handle database containing:
- Up to 50,000 products
- Up to 100,000 customers
- Up to 1,000,000 transactions annually
- Without significant performance degradation

**NFR-PER-008:** Receipt printing shall begin within 1 second of transaction completion.

**NFR-PER-009:** Dashboard widgets shall refresh in under 2 seconds.

**NFR-PER-010:** The system shall use less than 500 MB RAM during normal operations.

**NFR-PER-011:** Database backup of 1 GB shall complete within 2 minutes.

**NFR-PER-012:** The application installer shall be under 100 MB in size.

**NFR-PER-013:** System startup from idle state shall complete within 3 seconds.

**NFR-PER-014:** UI responsiveness shall maintain 60 FPS during interactions.

**NFR-PER-015:** Network latency for license validation shall not impact user experience (asynchronous operation).

### 5.2 Safety Requirements

**NFR-SAF-001:** The system shall automatically save transaction state every 30 seconds to prevent data loss in case of power failure.

**NFR-SAF-002:** The system shall provide manual backup function accessible to administrators.

**NFR-SAF-003:** The system shall implement automatic database backup:
- Daily backups retained for 7 days
- Weekly backups retained for 4 weeks
- Monthly backups retained for 12 months

**NFR-SAF-004:** The system shall validate database integrity on startup and alert if corruption detected.

**NFR-SAF-005:** The system shall implement transaction rollback capability in case of error during transaction processing.

**NFR-SAF-006:** The system shall prevent accidental deletion of critical data:
- Confirmation dialog for delete operations
- Soft delete (marking as inactive) rather than hard delete
- Administrator-only permission for permanent deletion

**NFR-SAF-007:** The system shall log all critical errors to both database and Windows Event Log for redundancy.

**NFR-SAF-008:** The system shall handle hardware device disconnection gracefully without application crash.

**NFR-SAF-009:** The system shall provide data recovery wizard for backup restoration.

**NFR-SAF-010:** The system shall implement graceful shutdown on system power loss (UPS integration).

### 5.3 Security Requirements

**NFR-SEC-001:** The system shall encrypt the database file using AES-256 encryption (SQLCipher).

**NFR-SEC-002:** User passwords shall be hashed using bcrypt with minimum 10 rounds.

**NFR-SEC-003:** The system shall enforce password complexity requirements as defined in REQ-EMP-004.

**NFR-SEC-004:** The system shall implement session management with:
- Unique session token generation
- Session timeout after 15 minutes inactivity
- Session invalidation on logout

**NFR-SEC-005:** The system shall never store payment card CVV codes.

**NFR-SEC-006:** The system shall store only last 4 digits of payment card numbers.

**NFR-SEC-007:** The system shall comply with PCI DSS requirements for payment data handling.

**NFR-SEC-008:** The system shall implement role-based access control preventing unauthorized feature access.

**NFR-SEC-009:** The system shall log all failed authentication attempts with IP address and timestamp.

**NFR-SEC-010:** The system shall lock user account after 5 consecutive failed login attempts for 15 minutes.

**NFR-SEC-011:** The system shall encrypt sensitive data in transit using TLS 1.2 or higher.

**NFR-SEC-012:** The system shall validate and sanitize all user inputs to prevent SQL injection attacks.

**NFR-SEC-013:** The system shall implement protection against cross-site scripting (XSS) in web-based components.

**NFR-SEC-014:** The system shall use Windows Credential Manager for secure storage of encryption keys.

**NFR-SEC-015:** The system shall require administrator approval for:
- Refunds over $100
- Discounts over 20%
- Transaction voids
- User account creation/deletion

**NFR-SEC-016:** The system shall mask sensitive information in logs (card numbers, passwords).

**NFR-SEC-017:** The system shall implement code signing for all executable files to prevent tampering.

**NFR-SEC-018:** The system shall validate license activation tokens using digital signatures.

**NFR-SEC-019:** The system shall comply with GDPR requirements for customer data privacy:
- Right to data access
- Right to data deletion
- Data portability

**NFR-SEC-020:** The system shall implement secure deletion of backup files (overwrite before delete).

### 5.4 Software Quality Attributes

#### 5.4.1 Reliability

**NFR-REL-001:** The system shall achieve 99.9% uptime during business hours.

**NFR-REL-002:** The system shall recover from database connection failure within 5 seconds.

**NFR-REL-003:** The system shall handle exceptions gracefully without application crash.

**NFR-REL-004:** The system shall maintain data consistency in case of unexpected shutdown.

**NFR-REL-005:** The system shall detect and recover from corrupted database files using backup.

#### 5.4.2 Availability

**NFR-AVL-001:** The system shall operate in offline mode when internet connectivity is unavailable.

**NFR-AVL-002:** License validation failures shall not prevent transaction processing during grace period.

**NFR-AVL-003:** Printer unavailability shall not prevent transaction completion (queue for later printing).

**NFR-AVL-004:** The system shall provide degraded mode operation if hardware peripherals are unavailable.

#### 5.4.3 Maintainability

**NFR-MNT-001:** The system code shall follow SOLID principles for maintainability.

**NFR-MNT-002:** The system shall implement logging at appropriate levels (Debug, Info, Warning, Error, Critical).

**NFR-MNT-003:** The system shall provide diagnostic tools for troubleshooting:
- Connection test utilities
- Database integrity check
- Log viewer

**NFR-MNT-004:** The system shall support in-place updates without data loss or requiring full reinstallation.

**NFR-MNT-005:** The system configuration shall be stored in editable configuration files (JSON/XML).

**NFR-MNT-006:** The system shall provide database schema version control for migration management.

#### 5.4.4 Portability

**NFR-PRT-001:** The system shall support both x86 and x64 architectures.

**NFR-PRT-002:** The system shall be deployable via:
- Windows installer (MSI)
- Self-extracting executable
- ClickOnce deployment (future)

**NFR-PRT-003:** The system shall support portable installation mode (run from USB drive without installation).

**NFR-PRT-004:** Database files shall be transferable between installations for backup/restore purposes.

#### 5.4.5 Usability

**NFR-USB-001:** New cashiers shall be able to process a basic transaction within 5 minutes of training.

**NFR-USB-002:** The system shall provide tooltips for all icons and buttons.

**NFR-USB-003:** The system shall use consistent terminology throughout the interface.

**NFR-USB-004:** The system shall provide keyboard shortcuts for all common operations.

**NFR-USB-005:** Error messages shall be clear, non-technical, and provide actionable solutions.

**NFR-USB-006:** The system shall support touch-optimized interface with minimum 44x44 pixel touch targets.

**NFR-USB-007:** The system shall provide visual feedback for all user actions within 100 milliseconds.

**NFR-USB-008:** The system shall follow accessibility guidelines (WCAG 2.1 Level AA) for future compliance.

#### 5.4.6 Testability

**NFR-TST-001:** The system shall achieve minimum 70% code coverage with automated unit tests.

**NFR-TST-002:** The system shall implement dependency injection for testability.

**NFR-TST-003:** The system shall provide test data generation utilities for QA testing.

**NFR-TST-004:** The system shall support test mode with mock payment processing.

#### 5.4.7 Scalability

**NFR-SCL-001:** The system architecture shall support future cloud synchronization without major refactoring.

**NFR-SCL-002:** The database schema shall be designed to support multi-location expansion (future).

**NFR-SCL-003:** The system shall support additional payment methods through plugin architecture (future).

**NFR-SCL-004:** The system shall support additional language localization through resource files (future).

### 5.5 Business Rules

**BR-001:** Discounts greater than 20% require manager authorization.

**BR-002:** Refunds must be processed within 30 days of purchase.

**BR-003:** Negative inventory levels are not permitted unless manager override is provided.

**BR-004:** Gift card purchases cannot be refunded after 24 hours.

**BR-005:** Employee discounts are limited to 15% and cannot be combined with other promotions.

**BR-006:** Tax-exempt customers must provide valid exemption certificate on file.

**BR-007:** Cash drawer must be reconciled at end of each shift.

**BR-008:** Price changes require manager authorization if they result in loss exceeding configured threshold.

**BR-009:** Credit card refunds must be issued to the same card used for original purchase.

**BR-010:** Void transactions require manager authorization after 24 hours of original sale.

**BR-011:** Loyalty points expire after 365 days of inactivity.

**BR-012:** Returns without receipt are accepted for store credit only, up to $50 value.

**BR-013:** Product prices must be greater than cost to prevent loss-making sales (with manager override option).

**BR-014:** Minimum transaction amount for card payment is $1.00.

**BR-015:** Maximum cash transaction limit is $10,000 (configurable for regulatory compliance).

---

## 6. Other Requirements

### 6.1 Database Requirements

**REQ-DB-001:** The system shall use SQLite 3.35 or higher as the database engine.

**REQ-DB-002:** The database shall be encrypted using SQLCipher 4.5+ with AES-256 encryption.

**REQ-DB-003:** The database file shall use WAL (Write-Ahead Logging) mode for improved concurrency.

**REQ-DB-004:** The database shall implement foreign key constraints for referential integrity.

**REQ-DB-005:** The database shall use appropriate indexes for frequently queried columns.

**REQ-DB-006:** The database schema shall support versioning for migration management.

**REQ-DB-007:** The database maximum size shall be limited to 10 GB with alerting at 8 GB.

**REQ-DB-008:** Database connection string shall be stored in encrypted configuration file.

### 6.2 Legal and Regulatory Requirements

**REQ-LEG-001:** The system shall comply with PCI DSS standards for payment card data security.

**REQ-LEG-002:** The system shall comply with GDPR regulations for customer data privacy in applicable regions.

**REQ-LEG-003:** The system shall maintain transaction records for minimum 7 years for tax compliance.

**REQ-LEG-004:** The system shall support tax calculation for multiple jurisdictions (configurable).

**REQ-LEG-005:** The system shall generate tax reports in formats required by regional tax authorities.

**REQ-LEG-006:** The system shall implement data retention policies compliant with local regulations.

**REQ-LEG-007:** The system shall provide customer data export functionality for GDPR compliance (right to data portability).

**REQ-LEG-008:** The system shall support data deletion requests for GDPR compliance (right to be forgotten).

### 6.3 Internationalization and Localization

**REQ-I18N-001:** The system shall support currency formatting based on regional settings.

**REQ-I18N-002:** The system shall support date/time formatting based on regional settings.

**REQ-I18N-003:** The system shall support number formatting (decimal separator, thousand separator).

**REQ-I18N-004:** The system shall store all text strings in resource files for future localization.

**REQ-I18N-005:** The system UI shall support right-to-left (RTL) languages (future feature).

**REQ-I18N-006:** The system shall support multiple tax configurations for different regions.

### 6.4 Installation and Deployment

**REQ-INS-001:** The system shall provide Windows Installer (MSI) package for deployment.

**REQ-INS-002:** The installer shall check for prerequisites:
- Windows version compatibility
- .NET 8 Runtime (install if missing)
- Minimum hardware requirements
- Available disk space

**REQ-INS-003:** The installer shall create Start Menu shortcuts and desktop icon.

**REQ-INS-004:** The installer shall register file associations for backup files (.posbak).

**REQ-INS-005:** The installer shall configure Windows Firewall exceptions for licensing communication.

**REQ-INS-006:** The system shall support silent installation for enterprise deployment.

**REQ-INS-007:** The uninstaller shall preserve database files and prompt user for backup.

### 6.5 Documentation Requirements

**REQ-DOC-001:** All public APIs shall be documented with XML comments.

**REQ-DOC-002:** Database schema shall be documented with entity-relationship diagrams.

**REQ-DOC-003:** User manual shall be provided in PDF and integrated help format.

**REQ-DOC-004:** Administrator guide shall include troubleshooting section.

**REQ-DOC-005:** Installation guide shall include step-by-step instructions with screenshots.

---

## Appendices

### Appendix A: Glossary

| Term | Definition |
|------|------------|
| **Barcode** | Machine-readable representation of data in visual format (UPC, EAN, QR Code) |
| **Cash Drawer** | Secure storage device for currency, typically opened electronically by POS system |
| **Cashier** | Employee role responsible for processing customer transactions |
| **CLV (Customer Lifetime Value)** | Total revenue expected from a customer throughout their relationship with business |
| **CRM** | Customer Relationship Management - system for managing customer interactions |
| **EAN** | European Article Number - 13-digit barcode standard |
| **Entity Framework Core** | Object-Relational Mapping (ORM) framework for .NET |
| **ESC/POS** | Standard printer command language for receipt printers |
| **GDPR** | General Data Protection Regulation - EU privacy law |
| **Grace Period** | Time allowed for system operation after license expiry or connectivity loss |
| **KPI** | Key Performance Indicator - measurable value demonstrating business effectiveness |
| **Loyalty Points** | Rewards earned by customers for purchases, redeemable for discounts |
| **MVVM** | Model-View-ViewModel - architectural pattern for WinUI applications |
| **ORM** | Object-Relational Mapping - technique for database interaction using objects |
| **PCI DSS** | Payment Card Industry Data Security Standard |
| **POS** | Point of Sale - location where customer transaction is completed |
| **SKU** | Stock Keeping Unit - unique identifier for product |
| **SQLCipher** | SQLite extension providing AES-256 encryption |
| **SQLite** | Lightweight embedded relational database engine |
| **TLS** | Transport Layer Security - cryptographic protocol for secure communications |
| **UPC** | Universal Product Code - 12-digit barcode standard |
| **WinUI** | Windows UI Library - Microsoft's native UI framework for Windows apps |

### Appendix B: Analysis Models

#### B.1 Use Case Diagram

**Primary Actors:**
- Cashier
- Manager
- Administrator
- Customer
- Inventory Clerk
- Accountant

**Use Cases:**

**Cashier Use Cases:**
- Process Sale
- Apply Discount
- Process Refund
- Print Receipt
- Search Product
- Clock In/Out

**Manager Use Cases:**
- View Reports
- Manage Inventory
- Authorize Refunds
- Manage Employees
- Cash Reconciliation
- Override Prices

**Administrator Use Cases:**
- Manage Users
- Configure System
- Activate License
- Backup/Restore Database
- View Audit Logs

**Inventory Clerk Use Cases:**
- Add Products
- Update Stock
- Create Purchase Order
- Receive Goods
- Manage Suppliers

**Accountant Use Cases:**
- View Financial Reports
- Record Expenses
- Tax Reporting
- Reconcile Accounts

**System Use Cases:**
- Validate License
- Update Inventory (automatic)
- Generate Alerts
- Backup Database (automatic)

#### B.2 Entity Relationship Diagram (ERD)

**Core Entities:**

1. **Users**
   - PK: UserID (int)
   - Username (string, unique)
   - PasswordHash (string)
   - RoleID (FK)
   - Email (string)
   - Phone (string)
   - Status (enum: Active/Inactive)
   - CreatedDate (datetime)

2. **Roles**
   - PK: RoleID (int)
   - RoleName (string)
   - Permissions (JSON)

3. **Products**
   - PK: ProductID (int)
   - ProductName (string)
   - SKU (string, unique)
   - Barcode (string, unique)
   - CategoryID (FK)
   - SupplierID (FK)
   - UnitCost (decimal)
   - UnitPrice (decimal)
   - StockQuantity (int)
   - ReorderLevel (int)
   - TaxCategoryID (FK)
   - Status (enum: Active/Inactive)
   - CreatedDate (datetime)
   - UpdatedDate (datetime)

4. **Categories**
   - PK: CategoryID (int)
   - CategoryName (string)
   - ParentCategoryID (FK, nullable)
   - Description (string)

5. **Suppliers**
   - PK: SupplierID (int)
   - SupplierName (string)
   - ContactPerson (string)
   - Email (string)
   - Phone (string)
   - Address (string)
   - Status (enum: Active/Inactive)

6. **Customers**
   - PK: CustomerID (int)
   - CustomerName (string)
   - Email (string)
   - Phone (string)
   - Address (string)
   - CustomerType (enum)
   - LoyaltyPoints (int)
   - CreatedDate (datetime)
   - LastPurchaseDate (datetime)

7. **Sales**
   - PK: SaleID (int)
   - SaleNumber (string, unique)
   - CustomerID (FK, nullable)
   - UserID (FK)
   - SaleDate (datetime)
   - Subtotal (decimal)
   - TaxAmount (decimal)
   - DiscountAmount (decimal)
   - TotalAmount (decimal)
   - Status (enum: Completed/Voided/Refunded)

8. **SaleItems**
   - PK: SaleItemID (int)
   - SaleID (FK)
   - ProductID (FK)
   - Quantity (int)
   - UnitPrice (decimal)
   - DiscountAmount (decimal)
   - TaxAmount (decimal)
   - LineTotal (decimal)

9. **Payments**
   - PK: PaymentID (int)
   - SaleID (FK)
   - PaymentMethod (enum)
   - Amount (decimal)
   - TenderedAmount (decimal)
   - ChangeAmount (decimal)
   - TransactionReference (string)
   - PaymentDate (datetime)

10. **PurchaseOrders**
    - PK: PurchaseOrderID (int)
    - PONumber (string, unique)
    - SupplierID (FK)
    - OrderDate (datetime)
    - ExpectedDeliveryDate (datetime)
    - Status (enum)
    - TotalAmount (decimal)
    - CreatedBy (FK to Users)

11. **PurchaseOrderItems**
    - PK: POItemID (int)
    - PurchaseOrderID (FK)
    - ProductID (FK)
    - OrderedQuantity (int)
    - ReceivedQuantity (int)
    - UnitCost (decimal)
    - LineTotal (decimal)

12. **InventoryTransactions**
    - PK: TransactionID (int)
    - ProductID (FK)
    - TransactionType (enum: Sale/Purchase/Adjustment/Return)
    - QuantityChange (int)
    - BalanceAfter (int)
    - ReferenceID (int, generic)
    - TransactionDate (datetime)
    - UserID (FK)

13. **Subscriptions**
    - PK: SubscriptionID (int)
    - LicenseKey (string, unique)
    - HardwareID (string)
    - PlanType (enum)
    - ActivationDate (datetime)
    - ExpiryDate (datetime)
    - Status (enum: Active/Expired/Suspended)
    - LastValidated (datetime)

14. **AuditLogs**
    - PK: LogID (int)
    - EventType (enum)
    - EventDescription (string)
    - UserID (FK, nullable)
    - TableName (string)
    - RecordID (int)
    - BeforeValue (JSON)
    - AfterValue (JSON)
    - EventDate (datetime)
    - IPAddress (string)

**Relationships:**

- Users **1:N** Sales (one user processes many sales)
- Users **1:N** AuditLogs
- Roles **1:N** Users
- Products **1:N** SaleItems
- Products **N:1** Categories
- Products **N:1** Suppliers
- Categories **1:N** Categories (self-reference for parent-child)
- Customers **1:N** Sales
- Sales **1:N** SaleItems
- Sales **1:N** Payments
- Suppliers **1:N** PurchaseOrders
- PurchaseOrders **1:N** PurchaseOrderItems
- Products **1:N** PurchaseOrderItems
- Products **1:N** InventoryTransactions

#### B.3 Data Flow Diagram (DFD)

**Level 0 - Context Diagram:**

```
External Entities:
- Cashier
- Manager
- Administrator
- Customer
- Supplier
- Hardware Devices (Scanner, Printer, Payment Terminal)
- Licensing Server

POS System (Single Process)

Data Flows:
Cashier → POS: Transaction Data, Product Queries
POS → Cashier: Receipt, Transaction Status
Customer → POS: Payment, Loyalty Card
POS → Customer: Receipt, Change
Scanner → POS: Barcode Data
POS → Printer: Receipt Data
Payment Terminal ↔ POS: Payment Authorization
Manager → POS: Reports Request, Configuration
POS → Manager: Reports, Analytics
Administrator → POS: System Configuration
POS → Licensing Server: Validation Request
Licensing Server → POS: Validation Response
```

**Level 1 - Main Processes:**

1. **Process 1.0: Transaction Processing**
   - Input: Product selection, payment data
   - Output: Receipt, updated inventory
   - Data Stores: Products, Sales, Inventory

2. **Process 2.0: Inventory Management**
   - Input: Product data, stock adjustments
   - Output: Inventory reports, low stock alerts
   - Data Stores: Products, Inventory Transactions

3. **Process 3.0: Purchase Management**
   - Input: Purchase orders, goods receipt
   - Output: Updated inventory, supplier invoices
   - Data Stores: Purchase Orders, Suppliers, Products

4. **Process 4.0: Customer Management**
   - Input: Customer data, purchase history
   - Output: Loyalty points, customer reports
   - Data Stores: Customers, Sales

5. **Process 5.0: Reporting & Analytics**
   - Input: Date range, report type
   - Output: Reports (PDF, Excel)
   - Data Stores: Sales, Products, Customers

6. **Process 6.0: User Authentication & Authorization**
   - Input: Username, password
   - Output: Session token, permissions
   - Data Stores: Users, Roles, Audit Logs

7. **Process 7.0: License Management**
   - Input: License key, hardware ID
   - Output: Activation status
   - Data Stores: Subscriptions

#### B.4 Activity Diagram - Process Sale Transaction

**Start State:** New Transaction Initiated

**Activities:**

1. Initialize Transaction
   - Create new sale record
   - Display empty cart

2. Scan/Enter Product (Loop)
   - Wait for barcode scan OR manual entry
   - Search product in database
   - **Decision:** Product found?
     - Yes: Add to cart, update display
     - No: Display error, prompt for manual entry

3. Review Cart
   - Display all items
   - Calculate subtotal

4. Apply Discounts (Optional)
   - **Decision:** Discount requested?
     - Yes: Validate authorization, apply discount
     - No: Skip to next step

5. Calculate Total
   - Add taxes
   - Subtract discounts
   - Display final total

6. Select Payment Method
   - **Decision:** Payment method?
     - Cash: Accept tendered amount, calculate change
     - Card: Initiate card terminal, wait for authorization
     - UPI: Display QR code, wait for payment
     - Split: Process multiple payment methods

7. Validate Payment
   - **Decision:** Payment successful?
     - Yes: Continue to next step
     - No: Return to step 6, try again

8. Finalize Transaction
   - Update inventory (deduct quantities)
   - Save sale record
   - Generate receipt

9. Print Receipt
   - Send to printer
   - Open cash drawer (if cash payment)

10. **Decision:** New transaction?
    - Yes: Return to step 1
    - No: End

**End State:** Transaction Completed

#### B.5 Sequence Diagram - User Login

**Actors:** User, UI Layer, Business Logic, Database

**Sequence:**

1. User → UI: Enter username and password, click Login
2. UI → Business Logic: ValidateCredentials(username, password)
3. Business Logic → Database: Query Users table
4. Database → Business Logic: Return user record
5. Business Logic: Hash entered password, compare with stored hash
6. **Decision:** Passwords match?
   - Yes:
     7. Business Logic → Database: Create session token
     8. Business Logic → Database: Log login event to AuditLogs
     9. Business Logic → UI: Return success with user details and permissions
     10. UI → User: Display main dashboard
   - No:
     7. Business Logic → Database: Log failed attempt
     8. Business Logic → UI: Return error message
     9. UI → User: Display "Invalid credentials" error

### Appendix C: To Be Determined (TBD) List

1. **TBD-001:** Exact subscription plan pricing (awaiting business decision)
2. **TBD-002:** Specific payment gateway providers to integrate (v2.0 feature)
3. **TBD-003:** Cloud synchronization service provider (Azure vs AWS) for v2.0
4. **TBD-004:** Mobile companion app platform (iOS, Android, or both) for v2.0
5. **TBD-005:** E-commerce platform integration priorities (Shopify, WooCommerce, Magento)
6. **TBD-006:** Additional language localizations (Spanish, French, German, etc.)
7. **TBD-007:** Hardware peripheral vendors for official compatibility certification
8. **TBD-008:** Third-party accounting software integrations (Tally, QuickBooks, Zoho Books)
9. **TBD-009:** AI analytics feature specifications for v2.0
10. **TBD-010:** Biometric authentication support (fingerprint, face recognition)
11. **TBD-011:** Kitchen Display System (KDS) integration for restaurant mode
12. **TBD-012:** Self-checkout kiosk mode specifications
13. **TBD-013:** Gift card printing and management system details
14. **TBD-014:** Advanced CRM features (email campaigns, SMS marketing)
15. **TBD-015:** Multi-currency support requirements
16. **TBD-016:** Franchise management features for multi-location businesses
17. **TBD-017:** Inventory forecasting and demand prediction algorithms
18. **TBD-018:** Integration with delivery platforms (Uber Eats, DoorDash, etc.)
19. **TBD-019:** Cryptocurrency payment acceptance
20. **TBD-020:** Environmental impact tracking (paperless receipt options, carbon footprint)

---

## Document Approval

This Software Requirements Specification has been reviewed and approved by the following stakeholders:

| Name | Role | Signature | Date |
|------|------|-----------|------|
| [Name] | Project Sponsor | ___________ | _____ |
| [Name] | Product Owner | ___________ | _____ |
| [Name] | Lead Developer | ___________ | _____ |
| [Name] | QA Lead | ___________ | _____ |
| [Name] | Database Administrator | ___________ | _____ |
| [Name] | Business Analyst | ___________ | _____ |

**Next Review Date:** [Date]

**Document Control:**
- Version: 1.0
- Status: Draft
- Confidentiality: Internal Use Only
- Distribution: Project Team, Stakeholders

---

**END OF DOCUMENT**