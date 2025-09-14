# Parca Frontend Application

This is the Angular frontend application for the Parca Management System. It provides a user-friendly interface for managing departments, processing rules, and parcel processing operations.

## Features

### 🏢 Department Management
- View all departments with summary statistics
- Create new departments with weight ranges and processing rules
- Edit existing departments
- Activate/deactivate departments
- Delete departments
- Filter departments by processing rules

### ⚙️ Processing Rules Management
- View all processing rules
- Create new processing rules with high-value thresholds
- Edit existing processing rules
- Activate/deactivate processing rules
- Delete processing rules

### 📦 Parcel Processing
- Upload XML files containing container data
- Select processing rules for container processing
- View detailed processing results
- Track high-value parcels
- View parcel distribution across departments

## Architecture

The application follows a **feature-based modular architecture** for better maintainability:

```
src/app/
├── core/                    # Core services and models
│   ├── models/             # TypeScript interfaces
│   │   ├── department.model.ts
│   │   ├── processing-rule.model.ts
│   │   └── parcel-processing.model.ts
│   └── services/           # API services
│       └── api.service.ts  # Main API service
├── features/               # Feature modules
│   ├── home/              # Dashboard/home page
│   ├── departments/       # Department management
│   ├── processing-rules/  # Processing rules management
│   └── parcel-processing/ # Parcel processing
├── shared/                # Shared components
│   └── components/
│       └── navbar/        # Navigation component
└── environments/          # Environment configurations
```

## Getting Started

### Prerequisites
- Node.js (version 18 or higher)
- Angular CLI (version 17 or higher)
- Parca.Api backend running

### Installation

1. Navigate to the Parca.App directory:
   ```bash
   cd Parca.App
   ```

2. Install dependencies:
   ```bash
   npm install
   ```

3. Configure the API URL in environment files:
   - For development: `src/environments/environment.development.ts`
   - For production: `src/environments/environment.ts`

### Running the Application

#### Development Server
```bash
npm start
# or
ng serve
```
The application will be available at `http://localhost:4200`

#### Production Build
```bash
npm run build
# or
ng build
```

#### Running Tests
```bash
npm test
# or
ng test
```

## Configuration

### Environment Configuration

#### Development (`environment.development.ts`)
```typescript
export const environment = {
  production: false,
  apiUrl: 'https://localhost:7142' // Parca.Api development URL
};
```

#### Production (`environment.ts`)
```typescript
export const environment = {
  production: true,
  apiUrl: 'https://your-api-domain.com' // Production API URL
};
```

### API Integration

The application integrates with the following Parca.Api endpoints:

- **Department Controller** (`/api/department`)
  - GET: Retrieve departments
  - POST: Create department
  - PUT: Update department
  - DELETE: Delete department
  - PATCH: Activate/deactivate department

- **Processing Rule Controller** (`/api/processingrule`)
  - GET: Retrieve processing rules
  - POST: Create processing rule
  - PUT: Update processing rule
  - DELETE: Delete processing rule
  - PATCH: Activate/deactivate processing rule

- **Parcel Processing Controller** (`/api/parcelprocessing`)
  - POST: Process container from XML file
  - GET: Retrieve processing rules

## Usage

### 1. Department Management
1. Navigate to "Departments" from the main menu
2. View the summary dashboard showing total, active, and inactive departments
3. Click "Add New Department" to create a department
4. Fill in the required information (name, weight range, processing rule)
5. Use the action buttons to edit, activate/deactivate, or delete departments

### 2. Processing Rules Management
1. Navigate to "Processing Rules" from the main menu
2. View all existing processing rules
3. Click "Add New Rule" to create a processing rule
4. Configure the rule name, description, high-value threshold, and status
5. Use the action buttons to edit, activate/deactivate, or delete rules

### 3. Parcel Processing
1. Navigate to "Parcel Processing" from the main menu
2. Select an XML file containing container data
3. Choose a processing rule from the dropdown
4. Click "Process Container" to submit
5. View the processing results including parcel details and statistics

## Styling

The application uses a custom SCSS-based styling system with:
- Responsive design principles
- Bootstrap-inspired utility classes
- Modern card-based layouts
- Consistent color scheme and typography
- Loading states and form validation styles

## Development Notes

### Component Structure
- All components are standalone Angular components
- Uses Angular 17+ features including signals and standalone components
- Implements reactive forms and HttpClient for API communication
- Error handling and loading states throughout the application

### State Management
- Simple service-based state management
- Reactive programming with RxJS observables
- Component-level state for form management

### Best Practices
- TypeScript strict mode enabled
- Responsive design implementation
- Accessibility considerations
- Error boundary implementation
- Performance optimizations

## Troubleshooting

### Common Issues

1. **API Connection Issues**
   - Verify the Parca.Api backend is running
   - Check the `apiUrl` in environment files
   - Ensure CORS is properly configured in the API

2. **File Upload Issues**
   - Ensure XML files are properly formatted
   - Check file size limits
   - Verify processing rules exist before uploading

3. **Build Issues**
   - Clear node_modules and reinstall: `rm -rf node_modules && npm install`
   - Update Angular CLI: `npm install -g @angular/cli@latest`

## Contributing

1. Follow the established folder structure
2. Use TypeScript interfaces for all data models
3. Implement error handling in all API calls
4. Add loading states for user feedback
5. Follow Angular style guide conventions
6. Test components before committing

## Future Enhancements

- Real-time updates using SignalR
- Advanced filtering and search capabilities
- Export functionality for processing results
- Dashboard analytics and charts
- User authentication and authorization
- Mobile-responsive enhancements
