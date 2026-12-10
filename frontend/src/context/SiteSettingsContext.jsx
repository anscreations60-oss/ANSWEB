import { createContext, useCallback, useContext, useEffect, useState } from 'react';
import api from '../api/client';

const DEFAULT_SITE_SETTINGS = {
  companyName: 'CineReach Media Pvt. Ltd.',
  officeTitle: 'Head Office',
  addressLine: '402, Pinnacle Business Park, Andheri West, Mumbai, Maharashtra 400053',
  shortAddress: 'Andheri West, Mumbai 400053, India',
  phone: '+91 22 4090 8800',
  alternatePhone: '1800 102 4499',
  contactEmail: 'enquiries@cinereachmedia.in',
  contactPointName: 'Sales & Agency Desk',
  businessHours: 'Mon – Sat, 9:30 AM – 7:00 PM IST'
};

const SiteSettingsContext = createContext({
  siteSettings: DEFAULT_SITE_SETTINGS,
  refreshSiteSettings: () => {}
});

export function SiteSettingsProvider({ children }) {
  const [siteSettings, setSiteSettings] = useState(DEFAULT_SITE_SETTINGS);

  const refreshSiteSettings = useCallback(() => {
    api.get('/public/site-settings')
      .then((res) => {
        if (res.data && res.data.companyName) {
          setSiteSettings(res.data);
        }
      })
      .catch(() => {});
  }, []);

  useEffect(() => {
    refreshSiteSettings();
  }, [refreshSiteSettings]);

  return (
    <SiteSettingsContext.Provider value={{ siteSettings, refreshSiteSettings }}>
      {children}
    </SiteSettingsContext.Provider>
  );
}

export function useSiteSettings() {
  return useContext(SiteSettingsContext);
}
