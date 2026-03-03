'use client';

import React, { useState } from 'react';
import ZestTextbox from 'jattac.libs.web.zest-textbox';
import ZestButton from 'jattac.libs.web.zest-button';
import { motion, AnimatePresence } from 'framer-motion';
import { getApiBaseUrl } from '../utils/ApiConfig';

interface Toast {
  id: number;
  message: string;
  type: 'success' | 'error';
}

export function DataSubmissionView() {
  const [manifestNumber, setManifestNumber] = useState('');
  const [billOfLadingNumber, setBillOfLadingNumber] = useState('');
  const [isProcessing, setIsProcessing] = useState(false);
  const [toasts, setToasts] = useState<Toast[]>([]);
  const [errors, setErrors] = useState<{ manifest?: string; bl?: string }>({});

  const validate = () => {
    const newErrors: { manifest?: string; bl?: string } = {};
    const alphanumericRegex = /^[a-z0-9]+$/i;

    if (!manifestNumber) {
      newErrors.manifest = 'Manifest Number is required';
    } else if (manifestNumber.length < 5) {
      newErrors.manifest = 'Manifest Number must be at least 5 characters';
    } else if (!alphanumericRegex.test(manifestNumber)) {
      newErrors.manifest = 'Manifest Number must be alphanumeric';
    }

    if (!billOfLadingNumber) {
      newErrors.bl = 'Bill of Lading Number is required';
    } else if (!alphanumericRegex.test(billOfLadingNumber)) {
      newErrors.bl = 'Bill of Lading Number must be alphanumeric';
    }

    setErrors(newErrors);
    return Object.keys(newErrors).length === 0;
  };

  const addToast = (message: string, type: 'success' | 'error') => {
    const id = Date.now();
    setToasts((prev) => [...prev, { id, message, type }]);
    setTimeout(() => {
      setToasts((prev) => prev.filter((t) => t.id !== id));
    }, 5000);
  };

  const handleProcess = async () => {
    if (!validate()) {
      return;
    }

    setIsProcessing(true);
    try {
      const response = await fetch(`${getApiBaseUrl()}/migration/process-single`, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({
          houseManifestNumber: manifestNumber,
          houseBillOfLadingNumber: billOfLadingNumber
        })
      });

      if (response.ok) {
        addToast('Record processed successfully!', 'success');
        setManifestNumber('');
        setBillOfLadingNumber('');
      } else {
        const error = await response.json();
        const errorMessage = error.Errors ? error.Errors.join(', ') : (error.Message || 'Failed to process record');
        addToast(`Error: ${errorMessage}`, 'error');
      }
    } catch (error) {
      console.error('Submission error:', error);
      addToast('An unexpected error occurred.', 'error');
    } finally {
      setIsProcessing(false);
    }
  };

  return (
    <div style={{ padding: '2rem', maxWidth: '800px', margin: '0 auto' }}>
      <motion.div 
        initial={{ opacity: 0, y: 20 }}
        animate={{ opacity: 1, y: 0 }}
        transition={{ duration: 0.8, ease: "easeOut" }}
      >
        <h2 style={{ fontSize: '3rem', marginBottom: '0.75rem', fontWeight: 900, letterSpacing: '-0.05em', background: 'linear-gradient(to right, var(--foreground), var(--primary))', WebkitBackgroundClip: 'text', WebkitTextFillColor: 'transparent' }}>
          Data Submission
        </h2>
        <p style={{ color: 'var(--muted-foreground)', fontSize: '1.2rem', marginBottom: '3.5rem', fontWeight: 500 }}>
          Execute a high-fidelity record transformation for individual data points.
        </p>

        <motion.div 
          whileHover={{ y: -5, boxShadow: '0 25px 50px -12px rgb(0 0 0 / 0.15), 0 0 15px var(--primary)' }}
          transition={{ duration: 0.3 }}
          style={{ 
            display: 'flex', 
            flexDirection: 'column', 
            gap: '2.5rem', 
            background: 'var(--card)', 
            padding: '4rem', 
            borderRadius: '2rem', 
            border: '1px solid var(--border)',
            boxShadow: '0 20px 25px -5px rgb(0 0 0 / 0.1), 0 8px 10px -6px rgb(0 0 0 / 0.1)',
            position: 'relative',
            overflow: 'hidden',
            backdropFilter: 'blur(8px)'
          }}
        >
          {/* Subtle decorative element */}
          <div className="dopamine-gradient" style={{ position: 'absolute', top: 0, left: 0, right: 0, height: '4px' }}></div>

          <div>
            <label style={{ display: 'block', marginBottom: '1rem', fontWeight: 700, fontSize: '0.9rem', textTransform: 'uppercase', letterSpacing: '0.05em', color: 'var(--primary)' }}>
              House Manifest Number
            </label>
            <ZestTextbox 
              placeholder="Enter manifest ID (e.g., 2025MSAHI...)"
              value={manifestNumber}
              onChange={(e) => {
                setManifestNumber(e.target.value);
                if (errors.manifest) setErrors(prev => ({ ...prev, manifest: undefined }));
              }}
              maxLength={50}
            />
            {errors.manifest && (
              <motion.span 
                initial={{ opacity: 0 }} 
                animate={{ opacity: 1 }} 
                style={{ color: 'var(--destructive)', fontSize: '0.85rem', marginTop: '0.5rem', display: 'block', fontWeight: 600 }}
              >
                {errors.manifest}
              </motion.span>
            )}
          </div>

          <div>
            <label style={{ display: 'block', marginBottom: '1rem', fontWeight: 700, fontSize: '0.9rem', textTransform: 'uppercase', letterSpacing: '0.05em', color: 'var(--primary)' }}>
              House Bill of Lading Number
            </label>
            <ZestTextbox 
              placeholder="Enter Bill of Lading ID"
              value={billOfLadingNumber}
              onChange={(e) => {
                setBillOfLadingNumber(e.target.value);
                if (errors.bl) setErrors(prev => ({ ...prev, bl: undefined }));
              }}
              maxLength={50}
            />
            {errors.bl && (
              <motion.span 
                initial={{ opacity: 0 }} 
                animate={{ opacity: 1 }} 
                style={{ color: 'var(--destructive)', fontSize: '0.85rem', marginTop: '0.5rem', display: 'block', fontWeight: 600 }}
              >
                {errors.bl}
              </motion.span>
            )}
          </div>

          <div style={{ marginTop: '1rem' }}>
            <ZestButton 
              zest={{ semanticType: 'confirm' }}
              disabled={isProcessing}
              onClick={handleProcess}
              style={{ width: '100%', height: '4rem', fontSize: '1.25rem', fontWeight: 800, borderRadius: '1rem' }}
            >
              {isProcessing ? 'Processing...' : 'Process Record'}
            </ZestButton>
          </div>
        </div>
      </motion.div>

      {/* Toast Notification System */}
      <div style={{ position: 'fixed', bottom: '2rem', right: '2rem', zIndex: 100, display: 'flex', flexDirection: 'column', gap: '1rem' }}>
        <AnimatePresence>
          {toasts.map((toast) => (
            <motion.div
              key={toast.id}
              initial={{ opacity: 0, x: 50, scale: 0.9 }}
              animate={{ opacity: 1, x: 0, scale: 1 }}
              exit={{ opacity: 0, scale: 0.95, transition: { duration: 0.2 } }}
              style={{
                padding: '1.25rem 2rem',
                borderRadius: '1rem',
                background: toast.type === 'success' ? 'var(--success)' : 'var(--destructive)',
                color: 'white',
                fontWeight: 600,
                boxShadow: '0 10px 15px -3px rgb(0 0 0 / 0.1)',
                minWidth: '300px',
                border: '1px solid rgba(255,255,255,0.1)'
              }}
            >
              {toast.message}
            </motion.div>
          ))}
        </AnimatePresence>
      </div>
    </div>
  );
}
