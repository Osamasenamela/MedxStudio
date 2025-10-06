class HospitalApp {
    static async searchPatients(term) {
        try {
            const response = await fetch(`/api/patient/search?term=${encodeURIComponent(term)}`);
            return await response.json();
        } catch (error) {
            console.error('Error searching patients:', error);
            return [];
        }
    }

    static async getPatientVitals(patientId, admissionId = null, days = 7) {
        try {
            const url = `/api/patient/${patientId}/vitals?admissionId=${admissionId}&days=${days}`;
            const response = await fetch(url);
            return await response.json();
        } catch (error) {
            console.error('Error fetching vitals:', error);
            return [];
        }
    }

    static formatDateTime(dateString) {
        return new Date(dateString).toLocaleString();
    }

    static showAlert(message, type = 'success') {
        const alertHtml = `
            <div class="alert alert-${type} alert-dismissible fade show" role="alert">
                ${message}
                <button type="button" class="btn-close" data-bs-dismiss="alert"></button>
            </div>
        `;

        const container = document.querySelector('.container-fluid main');
        if (container) {
            container.insertAdjacentHTML('afterbegin', alertHtml);
        }
    }

    static validateVitals(vitals) {
        const errors = [];

        if (vitals.bloodPressureSystolic && vitals.bloodPressureDiastolic) {
            if (vitals.bloodPressureSystolic <= vitals.bloodPressureDiastolic) {
                errors.push('Systolic pressure must be higher than diastolic pressure');
            }
        }

        if (vitals.temperature && (vitals.temperature < 35 || vitals.temperature > 42)) {
            errors.push('Temperature seems outside normal range (35-42°C)');
        }

        if (vitals.heartRate && (vitals.heartRate < 30 || vitals.heartRate > 200)) {
            errors.push('Heart rate seems outside normal range (30-200 bpm)');
        }

        return errors;
    }
}

// Auto-refresh functionality for critical data
document.addEventListener('DOMContentLoaded', function () {
    // Auto-refresh pending communications every 2 minutes
    if (document.querySelector('[data-refresh="communications"]')) {
        setInterval(async function () {
            // Refresh communication count
            try {
                const response = await fetch('/api/doctor/pending-communications-count');
                const data = await response.json();
                const badge = document.querySelector('#pending-comm-badge');
                if (badge && data.count > 0) {
                    badge.textContent = data.count;
                    badge.style.display = 'inline';
                } else if (badge) {
                    badge.style.display = 'none';
                }
            } catch (error) {
                console.error('Error refreshing communications:', error);
            }
        }, 