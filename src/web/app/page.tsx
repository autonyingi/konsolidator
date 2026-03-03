'use client';

import React, { useState } from 'react';
import { DashboardShell } from "./components/DashboardShell";
import { DataSubmissionView } from "./components/DataSubmissionView";
import { MigrationView } from "./components/MigrationView";
import { HistoryView } from "./components/HistoryView";
import ZestButton from "jattac.libs.web.zest-button";

export default function Home() {
  const [activeView, setActiveView] = useState('data-submission');

  const renderContent = () => {
    switch (activeView) {
      case 'data-submission':
        return <DataSubmissionView />;
      default:
        return <DataSubmissionView />;
    }
  };
  return (
    <DashboardShell onNavigate={setActiveView}>
      {renderContent()}
    </DashboardShell>
  );
}
