'use client';

import React, { useState, useEffect } from 'react';
import { createPortal } from 'react-dom';
import ZestTextbox from 'jattac.libs.web.zest-textbox';
import ZestButton from 'jattac.libs.web.zest-button';
import { motion, AnimatePresence } from 'framer-motion';
import { getApiBaseUrl } from '../utils/ApiConfig';
import toast from 'react-hot-toast';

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
  const [mounted, setMounted] = useState(false);

  useEffect(() => {
    setMounted(true);
  }, []);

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
      toast.error('Validation failed. Please check your inputs.');
      throw new Error('Validation failed');
    }

    try {
      const response = await fetch(`${getApiBaseUrl()}/migration/process-single`, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({
          houseManifestNumber: manifestNumber,
          houseBillOfLadingNumber: billOfLadingNumber
        })
      });

      if (!response.ok) {
        const errorData = await response.json().catch(() => ({}));
        const errorMessage = errorData.Errors ? errorData.Errors.join(', ') : (errorData.Message || 'Failed to process record');
        toast.error(`Error: ${errorMessage}`, { duration: 6000 });
        throw new Error(errorMessage);
      }

      toast.success('Record pushed to AKL International successfully!');
      setManifestNumber('');
      setBillOfLadingNumber('');
    } catch (error: any) {
      if (!(error instanceof Error) || error.message !== 'Validation failed') {
        if (error.message && !error.message.includes('Failed to process record') && !error.message.includes('Error:')) {
           toast.error(`System error: ${error.message}`);
        }
      }
      throw error;
    }
  };

  const isFormInvalid = !manifestNumber || 
                        manifestNumber.length < 5 || 
                        !/^[a-z0-9]+$/i.test(manifestNumber) ||
                        !billOfLadingNumber ||
                        !/^[a-z0-9]+$/i.test(billOfLadingNumber);

  return (
    <div style={{ padding: '2rem', maxWidth: '800px', margin: '0 auto' }}>
      <motion.div 
        initial={{ opacity: 0, y: 20 }}
        animate={{ opacity: 1, y: 0 }}
        transition={{ duration: 0.8 }}
      >
        <h2 style={{ fontSize: '2.5rem', marginBottom: '0.5rem', fontWeight: 800 }}>
          Data Submission
        </h2>
        <p style={{ color: 'var(--muted-foreground)', fontSize: '1.1rem', marginBottom: '3rem' }}>
          Push Data To AKL International
        </p>

        <motion.div 
          whileHover={{ y: -5 }}
          style={{ 
            display: 'flex', 
            flexDirection: 'column', 
            gap: '2.5rem', 
            background: 'var(--card)', 
            padding: '3.5rem', 
            borderRadius: '1.5rem', 
            border: '1px solid var(--border)',
            boxShadow: '0 20px 25px -5px rgb(0 0 0 / 0.1), 0 8px 10px -6px rgb(0 0 0 / 0.1)',
            position: 'relative',
            overflow: 'hidden'
          }}
        >
          <div className="dopamine-gradient" style={{ position: 'absolute', top: 0, left: 0, right: 0, height: '4px' }}></div>

          <div>
            <label style={{ display: 'block', marginBottom: '1rem', fontWeight: 700, fontSize: '0.9rem', textTransform: 'uppercase', letterSpacing: '0.05em', color: 'var(--primary)' }}>
              House Manifest Number
            </label>
            <ZestTextbox 
              placeholder="Enter Manifest Number"
              value={manifestNumber}
              onChange={(e) => {
                setManifestNumber(e.target.value);
                if (errors.manifest) setErrors(prev => ({ ...prev, manifest: undefined }));
              }}
              maxLength={50}
              zest={{ stretch: true }}
            />
            {errors.manifest && (
              <span style={{ color: 'var(--destructive)', fontSize: '0.85rem', marginTop: '0.5rem', display: 'block', fontWeight: 600 }}>
                {errors.manifest}
              </span>
            )}
          </div>

          <div>
            <label style={{ display: 'block', marginBottom: '1rem', fontWeight: 700, fontSize: '0.9rem', textTransform: 'uppercase', letterSpacing: '0.05em', color: 'var(--primary)' }}>
              House Bill Of Lading Number
            </label>
            <ZestTextbox 
              placeholder="Enter Bill Of Lading Number"
              value={billOfLadingNumber}
              onChange={(e) => {
                setBillOfLadingNumber(e.target.value);
                if (errors.bl) setErrors(prev => ({ ...prev, bl: undefined }));
              }}
              maxLength={50}
              zest={{ stretch: true }}
            />
            {errors.bl && (
              <span style={{ color: 'var(--destructive)', fontSize: '0.85rem', marginTop: '0.5rem', display: 'block', fontWeight: 600 }}>
                {errors.bl}
              </span>
            )}
          </div>

          <div style={{ marginTop: '1rem' }}>
            <ZestButton 
              zest={{ semanticType: 'upload' }}
              disabled={isFormInvalid}
              onClick={handleProcess}
              style={{ width: '100%', height: '4rem', fontSize: '1.25rem', fontWeight: 800, borderRadius: '1rem' }}
            >
              Submit
            </ZestButton>
          </div>
        </motion.div>
      </motion.div>
    </div>
  );
}
